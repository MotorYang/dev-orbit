using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace dev_orbit.Converters;

public class EditButtonTextConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isEditing)
        {
            return isEditing ? "阅览" : "编辑";
        }
        return "编辑";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
