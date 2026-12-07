using System.Globalization;
using System.Windows.Data;

namespace Go2HDR.Views;

// True when both bound values are the same object, e.g. a table row and the view model's current point.
public sealed class SameItem : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) =>
        values.Length == 2 && values[0] is not null && ReferenceEquals(values[0], values[1]);

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
