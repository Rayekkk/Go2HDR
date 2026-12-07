using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Go2HDR.Views;

// Wheel scrolling glides to where the wheel points instead of jumping three lines at a time. Scrollers that move by
// items (lists with CanContentScroll) keep the usual wheel, and so does everything when Windows turns animations off.
public static class SmoothScroll
{
    // Windows reports 120 per wheel notch; a touchpad reports smaller steps in proportion.
    public const double NotchDelta = 120;
    // WPF scrolls 16 px per line, Windows' wheel setting says how many lines a notch is.
    public const double LineHeight = 16;
    // Long enough to read as motion, short enough that a fast spin does not trail behind the wheel.
    private static readonly Duration Glide = new(TimeSpan.FromMilliseconds(250));

    public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached(
        "IsEnabled", typeof(bool), typeof(SmoothScroll), new PropertyMetadata(false, OnEnabledChanged));

    // The animated offset; each step moves the scroller there.
    private static readonly DependencyProperty OffsetProperty = DependencyProperty.RegisterAttached(
        "Offset", typeof(double), typeof(SmoothScroll), new PropertyMetadata(0.0, OnOffsetChanged));

    // Where the running glide ends, so the next notch adds to it; NaN when no glide runs.
    private static readonly DependencyProperty TargetProperty = DependencyProperty.RegisterAttached(
        "Target", typeof(double), typeof(SmoothScroll), new PropertyMetadata(double.NaN));

    public static bool GetIsEnabled(DependencyObject element)
    {
        return (bool)element.GetValue(IsEnabledProperty);
    }

    public static void SetIsEnabled(DependencyObject element, bool value)
    {
        element.SetValue(IsEnabledProperty, value);
    }

    // The offset a wheel turn of delta leads to from offset from, kept inside the scroller.
    public static double NextTarget(double from, double delta, double notchStep, double scrollableHeight)
    {
        return Math.Clamp(from - (delta / NotchDelta * notchStep), 0, scrollableHeight);
    }

    // Distance of one notch: Windows' lines per notch, or a whole page when it is set to scroll by pages.
    public static double NotchStep(int wheelScrollLines, double viewportHeight)
    {
        return wheelScrollLines < 0 ? viewportHeight : wheelScrollLines * LineHeight;
    }

    private static void OnEnabledChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
    {
        if (element is ScrollViewer viewer)
        {
            viewer.PreviewMouseWheel -= OnWheel;
            if ((bool)e.NewValue)
            {
                viewer.PreviewMouseWheel += OnWheel;
            }
        }
    }

    private static void OnWheel(object sender, MouseWheelEventArgs e)
    {
        var viewer = (ScrollViewer)sender;
        if (!SystemParameters.ClientAreaAnimation || viewer.CanContentScroll || viewer.ScrollableHeight <= 0 || !OwnsWheel(viewer, e.OriginalSource))
        {
            return;
        }
        double target = (double)viewer.GetValue(TargetProperty);
        double from = double.IsNaN(target) ? viewer.VerticalOffset : target;
        double to = NextTarget(from, e.Delta, NotchStep(SystemParameters.WheelScrollLines, viewer.ViewportHeight), viewer.ScrollableHeight);
        e.Handled = true;
        viewer.SetValue(TargetProperty, to);
        var glide = new DoubleAnimation(viewer.VerticalOffset, to, Glide) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
        glide.Completed += (_, _) =>
        {
            // A later notch may have started a new glide; its target stays.
            if ((double)viewer.GetValue(TargetProperty) == to)
            {
                viewer.ClearValue(TargetProperty);
            }
        };
        viewer.BeginAnimation(OffsetProperty, glide);
    }

    private static void OnOffsetChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
    {
        ((ScrollViewer)element).ScrollToVerticalOffset((double)e.NewValue);
    }

    // The wheel is this scroller's unless a scroller inside it can move, or it turned over a popup (an open list),
    // whose visual tree does not lead back here.
    private static bool OwnsWheel(ScrollViewer viewer, object source)
    {
        for (var node = source as DependencyObject; node is not null; node = Parent(node))
        {
            if (node == viewer)
            {
                return true;
            }
            if (node is ScrollViewer inner && inner.ScrollableHeight > 0)
            {
                return false;
            }
        }
        return false;
    }

    private static DependencyObject? Parent(DependencyObject node)
    {
        return node is Visual or System.Windows.Media.Media3D.Visual3D ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node);
    }
}
