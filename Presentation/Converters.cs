using Microsoft.UI.Xaml.Data;

namespace TerraNova.Presentation;

public class BooleanToFavoriteIconConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        return (value is bool isFavorite && isFavorite) ? "❤️" : "♡";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}
