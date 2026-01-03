using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace dev_orbit.Converters;

public class BoolToEyeIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isVisible)
        {
            // Eye icon (visible) = &#xe26c; (U+E26C - ph-eye-fill)
            // Eye slash icon (hidden) = &#xe26e; (U+E26E - ph-eye-slash-fill)
            return isVisible ? "\ue26c" : "\ue26e";
        }
        return "\ue26e"; // Default to eye slash (hidden)
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
