using System.Globalization;

namespace Daio.Converters;

/// <summary>
/// Returns 1.0 when the value is true, 0.4 when false.
/// Used to dim controls that are not currently available.
/// </summary>
public class BoolToOpacityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && b ? 1.0 : 0.4;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
