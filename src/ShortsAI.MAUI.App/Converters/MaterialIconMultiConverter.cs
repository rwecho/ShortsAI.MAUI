using System.Globalization;
using MauiIcons.Material;

namespace ShortsAI.MAUI.App.Converters;

public class MaterialIconMultiConverter : IMultiValueConverter
{
    public object? Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values != null && values.Length >= 2 && values[0] is MaterialIcons icon && values[1] is Color color)
        {
            return new FontImageSource
            {
                Glyph = ((char)icon).ToString(),
                FontFamily = "MaterialIcons",
                Color = color
            };
        }

        if (values != null && values.Length >= 1 && values[0] is MaterialIcons iconOnly)
        {
            return new FontImageSource
            {
                Glyph = ((char)iconOnly).ToString(),
                FontFamily = "MaterialIcons",
                Color = Colors.Black
            };
        }

        return null;
    }

    public object[]? ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
