using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace dev_orbit.Converters;

public class BoolToAccentConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isSelected && isSelected)
        {
            // Return AccentBlue resource when selected
            if (Application.Current?.Resources.TryGetResource("AccentBlue", null, out var resource) == true)
            {
                return resource;
            }
            return new SolidColorBrush(Color.Parse("#4A9EFF"));
        }

        // Return SecondaryText resource when not selected
        if (Application.Current?.Resources.TryGetResource("SecondaryText", null, out var secondaryResource) == true)
        {
            return secondaryResource;
        }
        return new SolidColorBrush(Color.Parse("#9CA3AF"));
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
