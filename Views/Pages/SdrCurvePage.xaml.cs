using Go2HDR.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace Go2HDR.Views.Pages;

public partial class SdrCurvePage : UserControl
{
    public SdrCurvePage()
    {
        InitializeComponent();
        DataContext = App.Services.GetRequiredService<SdrCurveViewModel>();
    }

    // A level picked on the graph scrolls its row into view.
    private void OnLevelSelected(object sender, SelectionChangedEventArgs e)
    {
        if (Levels.SelectedItem is { } item) Levels.ScrollIntoView(item);
    }
}
