using System.Globalization;
using MauiIcons.Material;
using Microsoft.Maui.Graphics.Converters;

namespace ShortsAI.MAUI.App.Converters;

public class MaterialIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is MaterialIcons icon)
        {
            var color = Colors.Black;

            if (parameter is Color pColor)
            {
                color = pColor;
            }
            else if (parameter is string pString)
            {
                var converter = new ColorTypeConverter();
                if (converter.CanConvertFrom(typeof(string)))
                {
                    try
                    {
                        var convertedColor = (Color?)converter.ConvertFromInvariantString(pString);
                        if (convertedColor != null)
                        {
                            color = convertedColor;
                        }
                    }
                    catch
                    {
                        // Fallback to default
                    }
                }
            }

            return new FontImageSource
            {
                Glyph = ((char)icon).ToString(),
                FontFamily = "MaterialIcons",
                Color = color
            };
        }
        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
