using System.Diagnostics;
using System.Globalization;

namespace Go2HDR.Services;

// What the tray agent reports to the settings window: HDR state and screen brightness.
public sealed record AgentStatus(bool IsStateAvailable, bool IsHdrActive, byte? Brightness)
{
    public static readonly AgentStatus Unknown = new(false, false, null);

    public string ToLine() => string.Create(CultureInfo.InvariantCulture,
        $"{AgentPipe.StatusPrefix}{(IsStateAvailable ? 1 : 0)} {(IsHdrActive ? 1 : 0)} {(Brightness is { } b ? b : -1)}");

    public static AgentStatus? Parse(string line)
    {
        if (!line.StartsWith(AgentPipe.StatusPrefix, StringComparison.Ordinal)) return null;
        string[] parts = line[AgentPipe.StatusPrefix.Length..].Split(' ');
        if (parts.Length != 3
            || !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int available)
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int active)
            || !int.TryParse(parts[2], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int brightness)
            || brightness is < -1 or > 100)
            return null;
        return new AgentStatus(available == 1, active == 1, brightness < 0 ? null : (byte)brightness);
    }
}

// The line protocol between the tray agent (server) and the settings window (client), one pipe per Windows session.
// Agent to window: "status <available 0|1> <hdr 0|1> <brightness or -1>" on every change, and "exit" before it quits.
// Window to agent: "reload" after it saved the settings.
public static class AgentPipe
{
    public const string StatusPrefix = "status ";
    public const string Exit = "exit";
    public const string Reload = "reload";
    public const string AgentExe = "Go2HDRAgent.exe";
    public const string WindowExe = "Go2HDR.exe";
    // Held by the running agent; the settings window starts the agent when it is free.
    public const string AgentMutex = @"Local\Go2HDR.Agent";

    public static string Name { get; } = $"Go2HDR.Agent.{Process.GetCurrentProcess().SessionId}";
}
