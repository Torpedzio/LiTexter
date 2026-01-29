using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace LiTexter.Converters;

public class StringToFontFamilyConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string fontFamily && !string.IsNullOrWhiteSpace(fontFamily))
        {
            try
            {
                return new FontFamily(fontFamily);
            }
            catch
            {
                return new FontFamily("Monospace");
            }
        }
        return new FontFamily("Monospace");
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}