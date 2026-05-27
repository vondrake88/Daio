using System.Globalization;

namespace Daio.Converters;

/// <summary>
/// Returns true when the value is not null, false when null.
/// Useful for IsVisible bindings that depend on an optional object being selected.
/// </summary>
public class IsNotNullConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is not null;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
