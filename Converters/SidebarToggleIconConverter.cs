using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace dev_orbit.Converters;

public class SidebarToggleIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isCollapsed)
        {
            return isCollapsed ? "»" : "«";
        }
        return "«";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
