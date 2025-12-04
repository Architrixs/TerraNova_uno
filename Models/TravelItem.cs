namespace TerraNova.Models;

public record TravelItem(
    string Title,
    string Country,
    string Price,
    string ImageUrl,
    string Description,
    double Rating,
    int ReviewCount,
    string[] VisitorAvatars,
    string Category,
    string ColorTint,
    string WeatherTemp,
    string WeatherCondition,
    string LocalTime,
    string BestSeason,
    string[] GalleryImages,
    string[] Activities
)
{
    public bool IsFavorite { get; init; } = false;
};
