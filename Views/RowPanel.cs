using System.Windows;
using System.Windows.Controls;

namespace Go2HDR.Views;

// A DockPanel for a setting row: text on the left, controls docked right. When the controls would leave the text less
// than MinFill, they move below it and wrap, so a narrow window never squeezes the text to a letter per line.
// A row with Top or Bottom children always lays out as a plain DockPanel.
public sealed class RowPanel : DockPanel
{
    private const double LineGap = 8;

    // Decided in measure, so the arranged rows match the height that was asked for.
    private bool split;

    public static readonly DependencyProperty MinFillProperty =
        DependencyProperty.Register(nameof(MinFill), typeof(double), typeof(RowPanel), new FrameworkPropertyMetadata(260.0, FrameworkPropertyMetadataOptions.AffectsMeasure));

    public double MinFill
    {
        get => (double)GetValue(MinFillProperty);
        set => SetValue(MinFillProperty, value);
    }

    protected override Size MeasureOverride(Size constraint)
    {
        split = Splits(constraint.Width);
        if (!split)
        {
            return base.MeasureOverride(constraint);
        }
        double top = MeasureText(constraint.Width);
        double controls = Flow(constraint.Width, arrange: false, 0);
        return new Size(constraint.Width, top + LineGap + controls);
    }

    protected override Size ArrangeOverride(Size arrangeSize)
    {
        if (!split)
        {
            return base.ArrangeOverride(arrangeSize);
        }
        double top = ArrangeText(arrangeSize.Width);
        Flow(arrangeSize.Width, arrange: true, top + LineGap);
        return arrangeSize;
    }

    private bool Splits(double width)
    {
        if (double.IsInfinity(width) || Children.Cast<UIElement>().Any(c => GetDock(c) is Dock.Top or Dock.Bottom))
        {
            return false;
        }
        double controls = 0;
        foreach (UIElement child in Controls())
        {
            child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            controls += child.DesiredSize.Width;
        }
        return controls > 0 && width - controls < MinFill;
    }

    // The left side as DockPanel lays it out: left-docked children in turn, the last one filling the rest.
    private double MeasureText(double width)
    {
        double used = 0;
        double height = 0;
        foreach (UIElement child in Text())
        {
            child.Measure(new Size(Math.Max(0, width - used), double.PositiveInfinity));
            used += child.DesiredSize.Width;
            height = Math.Max(height, child.DesiredSize.Height);
        }
        return height;
    }

    private double ArrangeText(double width)
    {
        UIElement[] text = [.. Text()];
        double height = text.Length == 0 ? 0 : text.Max(c => c.DesiredSize.Height);
        double x = 0;
        for (int i = 0; i < text.Length; i++)
        {
            double w = i == text.Length - 1 && LastChildFill ? Math.Max(0, width - x) : text[i].DesiredSize.Width;
            text[i].Arrange(new Rect(x, 0, w, height));
            x += w;
        }
        return height;
    }

    // The controls in their on-screen order (the first right-docked child sits rightmost), wrapped to the width and
    // right-aligned like the wide row; returns their height.
    private double Flow(double width, bool arrange, double y)
    {
        var lines = new List<List<UIElement>>();
        var line = new List<UIElement>();
        double lineWidth = 0;
        foreach (UIElement child in Controls().Reverse())
        {
            if (line.Count > 0 && lineWidth + child.DesiredSize.Width > width)
            {
                lines.Add(line);
                line = [];
                lineWidth = 0;
            }
            line.Add(child);
            lineWidth += child.DesiredSize.Width;
        }
        lines.Add(line);
        double height = 0;
        foreach (List<UIElement> row in lines)
        {
            double rowHeight = row.Count == 0 ? 0 : row.Max(c => c.DesiredSize.Height);
            double x = Math.Max(0, width - row.Sum(c => c.DesiredSize.Width));
            foreach (UIElement child in row.Where(_ => arrange))
            {
                child.Arrange(new Rect(x, y + height, child.DesiredSize.Width, rowHeight));
                x += child.DesiredSize.Width;
            }
            height += rowHeight + (row == lines[^1] ? 0 : LineGap);
        }
        return height;
    }

    private IEnumerable<UIElement> Controls() => Children.Cast<UIElement>().Where(c => c.Visibility != Visibility.Collapsed && GetDock(c) == Dock.Right);

    private IEnumerable<UIElement> Text() => Children.Cast<UIElement>().Where(c => c.Visibility != Visibility.Collapsed && GetDock(c) != Dock.Right);
}
