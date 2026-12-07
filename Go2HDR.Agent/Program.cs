using Go2HDR.Services;
using static Go2HDR.Agent.Win32;

namespace Go2HDR.Agent;

internal static unsafe class Program
{
    // uxtheme ordinals (Windows 10 1903+): SetPreferredAppMode(AllowDark) and FlushMenuThemes make the tray menu
    // follow the system light or dark mode.
    private const nint SetPreferredAppModeOrdinal = 135;
    private const nint FlushMenuThemesOrdinal = 136;
    private const int AppModeAllowDark = 1;

    private static int Main(string[] args)
    {
        if (args.Contains("--exit")) return CloseRunningAgent();

        using var mutex = new Mutex(false, AgentPipe.AgentMutex, out bool createdNew);
        if (!createdNew) return 0;

        _ = SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
        AllowDarkMenus();

        var settings = new SettingsService();
        settings.Load();
        var display = new DisplayConfigService();
        var hdr = new HdrService(display, settings);
        // Points an autostart task left by an older version (or another install folder) at this agent.
        _ = new AutostartService().SyncPathAsync();

        using (new TrayAgent(hdr, settings, display))
            TrayAgent.RunMessageLoop();
        return 0;
    }

    // Goes through the window, so the icon is removed instead of left behind (the installer uses this).
    private static int CloseRunningAgent()
    {
        nint window = FindWindow(TrayAgent.WindowClass, null);
        if (window == 0) return 1;
        _ = PostMessage(window, WM_CLOSE, 0, 0);
        return 0;
    }

    private static void AllowDarkMenus()
    {
        nint uxtheme = LoadLibraryEx("uxtheme.dll", 0, LOAD_LIBRARY_SEARCH_SYSTEM32);
        if (uxtheme == 0) return;
        var setMode = (delegate* unmanaged<int, int>)GetProcAddress(uxtheme, SetPreferredAppModeOrdinal);
        var flush = (delegate* unmanaged<void>)GetProcAddress(uxtheme, FlushMenuThemesOrdinal);
        if (setMode != null) _ = setMode(AppModeAllowDark);
        if (flush != null) flush();
    }
}
