using Go2HDR.Services;
using Go2HDR.ViewModels;
using Go2HDR.Views.Pages;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace Go2HDR;

public partial class App : Application
{
    private static Mutex? _mutex;
    private static bool _ownsMutex;
    private ServiceProvider? _serviceProvider;
    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        AppDomain.CurrentDomain.UnhandledException +=
            (_, ex) => AppLog.Write($"UnhandledException: {ex.ExceptionObject}");
        DispatcherUnhandledException +=
            (_, ex) => AppLog.Write("DispatcherUnhandledException", ex.Exception);

        try
        {
            StartupCore(e);
        }
        catch (Exception ex)
        {
            AppLog.Write("Startup failed.", ex);
            MessageBox.Show($"Go2HDR failed to start.\n\nDetails saved to:\n{AppLog.Path}",
                "Go2HDR", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
        }
    }

    private void StartupCore(StartupEventArgs e)
    {
        // One settings window per session: a second start (the tray icon, the Start menu, the Xbox library)
        // brings the first one to the front.
        _mutex = new Mutex(true, @"Local\Go2HDR.Window", out bool isNew);
        if (!isNew) { BringOtherWindow(); Shutdown(); return; }
        _ownsMutex = true;

        var sc = new ServiceCollection();
        sc.AddSingleton<SettingsService>();
        sc.AddSingleton<AutostartService>();
        sc.AddSingleton<UpdateService>();
        sc.AddSingleton<AgentLink>();
        sc.AddSingleton<DashboardViewModel>();
        sc.AddSingleton<SdrCurveViewModel>();
        sc.AddSingleton<SettingsViewModel>();
        sc.AddSingleton<DashboardPage>();
        sc.AddSingleton<SdrCurvePage>();
        sc.AddSingleton<SettingsPage>();
        sc.AddSingleton<MainWindow>();
        _serviceProvider = sc.BuildServiceProvider();
        Services = _serviceProvider;

        var settings = Services.GetRequiredService<SettingsService>();
        settings.Load();

        Theme.Load(this, settings.Current.Theme);

        // The agent does the work; this window only shows and edits. Starts the agent if it is not running.
        Services.GetRequiredService<AgentLink>().Start();

        // A newer version shows as a banner on the Overview page (DashboardViewModel).
        if (settings.Current.CheckUpdatesOnStartup)
            _ = Services.GetRequiredService<UpdateService>().CheckAsync();

        Services.GetRequiredService<MainWindow>().Show();

        base.OnStartup(e);
    }

    private static void BringOtherWindow()
    {
        using var self = Process.GetCurrentProcess();
        foreach (var other in Process.GetProcessesByName(self.ProcessName))
        {
            using (other)
            {
                nint window = other.Id == self.Id ? 0 : other.MainWindowHandle;
                if (window == 0) continue;
                _ = ShowWindow(window, SwRestore);
                _ = SetForegroundWindow(window);
                return;
            }
        }
    }

    private const int SwRestore = 9;

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ShowWindow(nint window, int command);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetForegroundWindow(nint window);

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        _serviceProvider = null;
        if (_ownsMutex && _mutex is not null)
        {
            _mutex.ReleaseMutex();
            _ownsMutex = false;
        }
        _mutex?.Dispose();
        _mutex = null;
        base.OnExit(e);
    }
}
