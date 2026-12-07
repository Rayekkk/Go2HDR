using System.IO.Pipes;
using Go2HDR.Services;

namespace Go2HDR.Agent;

// The pipe the settings window listens on (protocol: AgentPipe). Each client gets the last status at once and every
// change after it. Writes are queued per client, so a stalled window never blocks the agent's window thread.
internal sealed class StatusPipe : IDisposable
{
    private readonly Action _onReload;
    private readonly CancellationTokenSource _stop = new();
    private readonly List<Client> _clients = [];
    private string _last = AgentStatus.Unknown.ToLine();

    public StatusPipe(Action onReload) => _onReload = onReload;

    public void Start() => _ = AcceptAsync();

    public void Publish(string line)
    {
        lock (_clients)
        {
            if (line.StartsWith(AgentPipe.StatusPrefix, StringComparison.Ordinal)) _last = line;
            foreach (var client in _clients) client.Send(line);
        }
    }

    private async Task AcceptAsync()
    {
        while (!_stop.IsCancellationRequested)
        {
            NamedPipeServerStream? server = null;
            try
            {
                // CurrentUserOnly: only this user's processes may connect.
                server = new NamedPipeServerStream(AgentPipe.Name, PipeDirection.InOut,
                    NamedPipeServerStream.MaxAllowedServerInstances, PipeTransmissionMode.Byte,
                    PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                await server.WaitForConnectionAsync(_stop.Token).ConfigureAwait(false);
                _ = ServeAsync(server);
                server = null;
            }
            catch (OperationCanceledException)
            {
                server?.Dispose();
                return;
            }
            catch (Exception ex)
            {
                server?.Dispose();
                AppLog.Write("The status pipe failed; retrying.", ex);
                try { await Task.Delay(1000, _stop.Token).ConfigureAwait(false); }
                catch (OperationCanceledException) { return; }
            }
        }
    }

    private async Task ServeAsync(NamedPipeServerStream server)
    {
        var client = new Client(server);
        lock (_clients)
        {
            _clients.Add(client);
            client.Send(_last);
        }
        try
        {
            using var reader = new StreamReader(server, leaveOpen: true);
            while (await reader.ReadLineAsync(_stop.Token).ConfigureAwait(false) is { } line)
            {
                if (line == AgentPipe.Reload) _onReload();
            }
        }
        catch (Exception ex) when (ex is IOException or OperationCanceledException or ObjectDisposedException)
        {
        }
        finally
        {
            lock (_clients) _clients.Remove(client);
            client.Dispose();
        }
    }

    public void Dispose()
    {
        _stop.Cancel();
        lock (_clients)
        {
            foreach (var client in _clients) client.Dispose();
            _clients.Clear();
        }
    }

    private sealed class Client(NamedPipeServerStream pipe) : IDisposable
    {
        private readonly StreamWriter _writer = new(pipe) { AutoFlush = true };
        private Task _tail = Task.CompletedTask;

        // Called under the list lock, so lines keep their order.
        public void Send(string line) => _tail = _tail.ContinueWith(async _ =>
        {
            try { await _writer.WriteLineAsync(line).ConfigureAwait(false); }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException) { }
        }, TaskScheduler.Default).Unwrap();

        // Disposing the writer closes the pipe under it.
        public void Dispose()
        {
            try { _writer.Dispose(); }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException) { }
        }
    }
}
