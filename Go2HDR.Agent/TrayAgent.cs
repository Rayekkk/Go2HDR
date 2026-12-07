using System.Diagnostics;
using System.Runtime.InteropServices;
using Go2HDR.Services;
using static Go2HDR.Agent.Win32;

namespace Go2HDR.Agent;

// The background part of Go2HDR: a hidden window that hears display changes, resume and brightness from Windows,
// applies the SDR level through HdrService, shows the tray icon and reports to the settings window over StatusPipe.
// A hidden top-level popup, not a message-only window: only top-level windows get the TaskbarCreated broadcast and
// WM_DISPLAYCHANGE, and the menu needs a window that can take the foreground.
internal sealed unsafe class TrayAgent : IDisposable
{
    internal const string WindowClass = "Go2HDR.Agent";
    private const string SettingsProcess = "Go2HDR";
    private const uint CallbackMessage = WM_APP + 1;
    // Posted by the pipe from a pool thread: reload the settings on the window thread.
    private const uint ReloadMessage = WM_APP + 2;
    private const uint IconId = 1;
    private const nuint RefreshTimer = 1;
    private const int MaxTipLength = 127;
    // The C# compiler stores the ApplicationIcon as icon group 32512, and NativeAOT keeps the Win32 resources.
    private const nint AppIconResource = 32512;
    private const nuint OpenCommand = 1;
    private const nuint ExitCommand = 2;
    private const nuint StatusLine = 3;

    // The panel's brightness as it is now (follows adaptive brightness), and the power plan's brightness setting.
    // Windows sends the current value of each right after registering. A PC without a built-in panel sends only the
    // power plan's, so that one counts until the panel's has come once.
    private static readonly Guid CurrentBrightness = new("8ffee2c6-2d01-46be-adb9-398addc5b4ff");
    private static readonly Guid PlanBrightness = new("aded5e82-b909-4619-9949-f5d71dac0bcb");

    private readonly HdrService _hdr;
    private readonly SettingsService _settings;
    private readonly DisplayConfigService _display;
    private readonly StatusPipe _pipe;
    private readonly nint _window;
    private readonly nint _icon;
    private readonly uint _taskbarCreated;
    private readonly nint[] _powerNotifications;
    private readonly GCHandle<TrayAgent> _self;
    private bool _panelBrightnessSeen;

    public TrayAgent(HdrService hdr, SettingsService settings, DisplayConfigService display)
    {
        _hdr = hdr;
        _settings = settings;
        _display = display;
        nint instance = GetModuleHandle(0);
        _taskbarCreated = RegisterWindowMessage("TaskbarCreated");
        RegisterWindowClass(instance);
        _window = CreateWindowEx(0, WindowClass, "Go2HDR", WS_POPUP, 0, 0, 0, 0, 0, 0, instance, 0);
        _self = new GCHandle<TrayAgent>(this);
        _ = SetWindowLongPtr(_window, GWLP_USERDATA, GCHandle<TrayAgent>.ToIntPtr(_self));
        _icon = LoadImage(instance, AppIconResource, IMAGE_ICON, GetSystemMetrics(SM_CXSMICON), GetSystemMetrics(SM_CYSMICON), 0);
        _pipe = new StatusPipe(() => PostMessage(_window, ReloadMessage, 0, 0));
        _hdr.Changed += OnHdrChanged;
        AddIcon();
        _hdr.Poll(forceRefresh: true);
        _powerNotifications =
        [
            RegisterPowerSettingNotification(_window, in CurrentBrightness, DEVICE_NOTIFY_WINDOW_HANDLE),
            RegisterPowerSettingNotification(_window, in PlanBrightness, DEVICE_NOTIFY_WINDOW_HANDLE),
        ];
        _pipe.Start();
    }

    public static void RunMessageLoop()
    {
        while (GetMessage(out Msg message, 0, 0, 0) > 0)
        {
            _ = TranslateMessage(in message);
            _ = DispatchMessage(in message);
        }
    }

    public void Dispose()
    {
        _hdr.Changed -= OnHdrChanged;
        foreach (nint handle in _powerNotifications)
            if (handle != 0) _ = UnregisterPowerSettingNotification(handle);
        _pipe.Dispose();
        _ = DestroyWindow(_window);
        _ = DestroyIcon(_icon);
        _self.Dispose();
    }

    private static void RegisterWindowClass(nint instance)
    {
        fixed (char* name = WindowClass)
        {
            var windowClass = new WndClassEx
            {
                Size = (uint)sizeof(WndClassEx),
                WndProc = &WindowProc,
                Instance = instance,
                ClassName = name,
            };
            _ = RegisterClassEx(in windowClass);
        }
    }

    [UnmanagedCallersOnly]
    private static nint WindowProc(nint window, uint message, nint wParam, nint lParam)
    {
        nint state = GetWindowLongPtr(window, GWLP_USERDATA);
        if (state == 0) return DefWindowProc(window, message, wParam, lParam);
        try
        {
            return GCHandle<TrayAgent>.FromIntPtr(state).Target.OnMessage(message, wParam, lParam);
        }
        catch (Exception ex)
        {
            // An exception must not cross into Windows: that would end the process.
            AppLog.Write($"Handling window message 0x{message:X} failed.", ex);
            return 0;
        }
    }

    private nint OnMessage(uint message, nint wParam, nint lParam)
    {
        if (message == _taskbarCreated)
        {
            // Explorer restarted and lost every icon.
            AddIcon();
            return 0;
        }
        switch (message)
        {
            case WM_DISPLAYCHANGE:
                // HDR switched, a display came or went: read the state again once things settle.
                ScheduleRefresh(350);
                break;
            case WM_POWERBROADCAST when wParam is PBT_APMRESUMEAUTOMATIC or PBT_APMRESUMESUSPEND:
                ScheduleRefresh(1000);
                return 1;
            case WM_POWERBROADCAST when wParam == PBT_POWERSETTINGCHANGE:
                OnPowerSetting(*(PowerBroadcastSetting*)lParam);
                return 1;
            case WM_TIMER when (nuint)wParam == RefreshTimer:
                _ = KillTimer(_window, RefreshTimer);
                _display.InvalidateCache();
                _hdr.Poll(forceRefresh: true);
                return 0;
            case ReloadMessage:
                _settings.Load();
                _hdr.Refresh();
                return 0;
            case CallbackMessage:
                OnIconEvent(wParam, lParam);
                return 0;
            case WM_CLOSE:
                _ = DestroyWindow(_window);
                return 0;
            case WM_DESTROY:
                RemoveIcon();
                PostQuitMessage(0);
                return 0;
        }
        return DefWindowProc(_window, message, wParam, lParam);
    }

    private void ScheduleRefresh(uint milliseconds)
    {
        _display.InvalidateCache();
        _ = SetTimer(_window, RefreshTimer, milliseconds, 0);
    }

    private void OnPowerSetting(in PowerBroadcastSetting setting)
    {
        if (setting.DataLength < sizeof(uint) || setting.Data > 100) return;
        if (setting.PowerSetting == CurrentBrightness)
        {
            if (!_panelBrightnessSeen) AppLog.Write($"Panel brightness reported: {setting.Data} %.");
            _panelBrightnessSeen = true;
            _hdr.SetBrightness((byte)setting.Data);
        }
        else if (setting.PowerSetting == PlanBrightness && !_panelBrightnessSeen)
        {
            _hdr.SetBrightness((byte)setting.Data);
        }
    }

    private void OnHdrChanged()
    {
        _pipe.Publish(_hdr.Status.ToLine());
        UpdateTip();
    }

    // NOTIFYICON_VERSION_4: the event is in LOWORD(lParam), the anchor point in wParam. A click or Enter opens the
    // window; the menu comes with the context click.
    private void OnIconEvent(nint wParam, nint lParam)
    {
        uint iconEvent = (uint)(lParam & 0xFFFF);
        if (iconEvent is NIN_SELECT or NIN_KEYSELECT)
        {
            OpenSettings();
            return;
        }
        if (iconEvent != WM_CONTEXTMENU) return;
        int x = (short)(wParam & 0xFFFF);
        int y = (short)((wParam >> 16) & 0xFFFF);
        // Without the foreground the menu would not close on a click elsewhere.
        _ = SetForegroundWindow(_window);
        nint menu = CreatePopupMenu();
        _ = AppendMenu(menu, MF_STRING | MF_GRAYED, StatusLine, StatusText());
        _ = AppendMenu(menu, MF_SEPARATOR, 0, null);
        _ = AppendMenu(menu, MF_STRING, OpenCommand, "Open Go2HDR");
        _ = SetMenuDefaultItem(menu, (uint)OpenCommand, 0);
        _ = AppendMenu(menu, MF_SEPARATOR, 0, null);
        _ = AppendMenu(menu, MF_STRING, ExitCommand, "Exit");
        int chosen = TrackPopupMenuEx(menu, TPM_RETURNCMD | TPM_RIGHTBUTTON | TPM_NONOTIFY, x, y, _window, 0);
        _ = DestroyMenu(menu);
        _ = PostMessage(_window, WM_NULL, 0, 0);
        if ((nuint)chosen == OpenCommand) OpenSettings();
        else if ((nuint)chosen == ExitCommand) ExitProgram();
    }

    private string StatusText()
    {
        if (!_hdr.IsStateAvailable) return "HDR unavailable";
        if (!_hdr.IsHdrActive) return "HDR off";
        if (!_settings.Current.IsEnabled) return "HDR on · adjustment paused";
        return _hdr.Brightness is { } b
            ? $"HDR on · {b} % → SDR {_settings.GetSdrValue(b)}"
            : "HDR on";
    }

    // The whole program ends: the settings window first, then the icon and this process.
    // WM_CLOSE alone (Go2HDRAgent --exit, the installer) ends only the agent.
    private void ExitProgram()
    {
        _pipe.Publish(AgentPipe.Exit);
        foreach (Process window in Process.GetProcessesByName(SettingsProcess))
        {
            using (window)
                if (window.MainWindowHandle != 0) _ = PostMessage(window.MainWindowHandle, WM_CLOSE, 0, 0);
        }
        _ = PostMessage(_window, WM_CLOSE, 0, 0);
    }

    private static void OpenSettings()
    {
        string path = Path.Combine(AppContext.BaseDirectory, AgentPipe.WindowExe);
        if (File.Exists(path))
            _ = ShellExecute(0, "open", path, null, AppContext.BaseDirectory, SW_SHOWNORMAL);
        else
            AppLog.Write($"The settings window is missing: {path}");
    }

    private void AddIcon()
    {
        NotifyIconData data = IconData(NIF_MESSAGE | NIF_ICON | NIF_TIP | NIF_SHOWTIP);
        // No notification area (Xbox full screen experience): the agent keeps working without an icon.
        if (!Shell_NotifyIcon(NIM_ADD, in data)) return;
        data.TimeoutOrVersion = NOTIFYICON_VERSION_4;
        _ = Shell_NotifyIcon(NIM_SETVERSION, in data);
    }

    private void UpdateTip()
    {
        NotifyIconData data = IconData(NIF_TIP | NIF_SHOWTIP);
        _ = Shell_NotifyIcon(NIM_MODIFY, in data);
    }

    private void RemoveIcon()
    {
        NotifyIconData data = IconData(0);
        _ = Shell_NotifyIcon(NIM_DELETE, in data);
    }

    private NotifyIconData IconData(uint flags)
    {
        var data = new NotifyIconData
        {
            Size = (uint)sizeof(NotifyIconData),
            Window = _window,
            Id = IconId,
            Flags = flags,
            CallbackMessage = CallbackMessage,
            Icon = _icon,
        };
        string tip = $"Go2HDR — {StatusText()}";
        tip.AsSpan(0, Math.Min(tip.Length, MaxTipLength)).CopyTo(new Span<char>(data.Tip, MaxTipLength));
        return data;
    }
}
