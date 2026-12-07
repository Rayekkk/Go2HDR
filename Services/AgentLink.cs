using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Windows;

namespace Go2HDR.Services;

// The settings window's view of the tray agent: HDR state and brightness from its pipe, and a "reload" after every
// save so the agent applies the new curve. Starts the agent when it is not running (closed from the tray, crashed).
// Events come from a pool thread; the view models move them to the UI thread.
public sealed class AgentLink : IDisposable
{
    private readonly CancellationTokenSource _stop = new();
    private readonly object _writeLock = new();
    private StreamWriter? _writer;

    public AgentStatus Status { get; private set; } = AgentStatus.Unknown;
    public bool IsHdrActive => Status.IsHdrActive;
    public bool IsStateAvailable => Status.IsStateAvailable;
    public byte? Brightness => Status.Brightness;

    public event Action<bool>? HdrStateChanged;
    public event Action<bool>? HdrAvailabilityChanged;
    public event Action<byte>? BrightnessChanged;

    public AgentLink(SettingsService settings) => settings.Changed += () => Send(AgentPipe.Reload);

    public void Start() => _ = RunAsync();

    private async Task RunAsync()
    {
        while (!_stop.IsCancellationRequested)
        {
            StartAgentIfMissing();
            try
            {
                using var pipe = new NamedPipeClientStream(".", AgentPipe.Name, PipeDirection.InOut,
                    PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                await pipe.ConnectAsync(3000, _stop.Token).ConfigureAwait(false);
                using var reader = new StreamReader(pipe, leaveOpen: true);
                lock (_writeLock) _writer = new StreamWriter(pipe, leaveOpen: true) { AutoFlush = true };
                while (await reader.ReadLineAsync(_stop.Token).ConfigureAwait(false) is { } line)
                {
                    if (line == AgentPipe.Exit)
                    {
                        // Exit from the tray menu ends the whole program, this window included.
                        _ = Application.Current.Dispatcher.InvokeAsync(Application.Current.Shutdown);
                        return;
                    }
                    if (AgentStatus.Parse(line) is { } status) Apply(status);
                }
            }
            catch (OperationCanceledException) when (_stop.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex) when (ex is IOException or TimeoutException or UnauthorizedAccessException)
            {
            }
            finally
            {
                lock (_writeLock) _writer = null;
            }

            // The agent is gone: show the state as unknown until it is back.
            Apply(AgentStatus.Unknown);
            try { await Task.Delay(1000, _stop.Token).ConfigureAwait(false); }
            catch (OperationCanceledException) { return; }
        }
    }

    private void Apply(AgentStatus status)
    {
        AgentStatus old = Status;
        Status = status;
        if (old.IsStateAvailable != status.IsStateAvailable) HdrAvailabilityChanged?.Invoke(status.IsStateAvailable);
        if (old.IsHdrActive != status.IsHdrActive) HdrStateChanged?.Invoke(status.IsHdrActive);
        if (status.Brightness is { } b && old.Brightness != b) BrightnessChanged?.Invoke(b);
    }

    private void Send(string line)
    {
        lock (_writeLock)
        {
            try { _writer?.WriteLine(line); }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException) { }
        }
    }

    private static void StartAgentIfMissing()
    {
        if (Mutex.TryOpenExisting(AgentPipe.AgentMutex, out Mutex? running))
        {
            running.Dispose();
            return;
        }
        string path = Path.Combine(AppContext.BaseDirectory, AgentPipe.AgentExe);
        try
        {
            using var _ = Process.Start(new ProcessStartInfo(path) { UseShellExecute = false, WorkingDirectory = AppContext.BaseDirectory });
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            AppLog.Write($"Starting the tray agent failed: {path}", ex);
        }
    }

    public void Dispose()
    {
        // Not disposed: the read loop may still hold its token while it ends.
        _stop.Cancel();
    }
}
