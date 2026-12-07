using Go2HDR.ViewModels;
using Go2HDR.Views.Pages;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;

namespace Go2HDR;

// The settings window. Closing it ends only this process; the tray agent keeps adjusting the SDR level.
public partial class MainWindow : FluentWindow
{
    public MainWindow()
    {
        InitializeComponent();
        // The window follows a light/dark switch in Windows while it is open.
        SystemThemeWatcher.Watch(this, Theme.Backdrop, updateAccents: true);
        Rail.DataContext = App.Services.GetRequiredService<DashboardViewModel>();
        Loaded += (_, _) => NavOverview.IsChecked = true;
    }

    private void OnNavChecked(object sender, RoutedEventArgs e)
    {
        // The pages are singletons, so each keeps its state between visits.
        PageHost.Content = sender == NavCurve ? App.Services.GetRequiredService<SdrCurvePage>()
            : sender == NavSettings ? App.Services.GetRequiredService<SettingsPage>()
            : App.Services.GetRequiredService<DashboardPage>();
    }
}
