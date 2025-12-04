using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TerraNova.Models;

namespace TerraNova.Presentation;

public partial class MainModel : ObservableObject
{
    private readonly INavigator _navigator;
    private readonly List<TravelItem> _allTravelItems = new();
    
    public ObservableCollection<TravelItem> FilteredTravelItems { get; } = new();

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    public MainModel(INavigator navigator)
    {
        _navigator = navigator;
        LoadWowData();
    }

    partial void OnSearchQueryChanged(string value) => FilterItems();

    [RelayCommand]
    private void ToggleFavorite(TravelItem item)
    {
        if (item is null) return;

        var updatedItem = item with { IsFavorite = !item.IsFavorite };

        // Update the master list
        var allItemsIndex = _allTravelItems.FindIndex(x => x.Title == item.Title);
        if (allItemsIndex != -1)
        {
            _allTravelItems[allItemsIndex] = updatedItem;
        }

        // Update the filtered list currently displayed
        var filteredIndex = FilteredTravelItems.IndexOf(item);
        if (filteredIndex != -1)
        {
            FilteredTravelItems[filteredIndex] = updatedItem;
        }
    }

    private void FilterItems()
    {
        FilteredTravelItems.Clear();

        var filtered = string.IsNullOrWhiteSpace(SearchQuery)
            ? _allTravelItems
            : _allTravelItems.Where(item =>
                item.Title.Contains(SearchQuery, System.StringComparison.OrdinalIgnoreCase) ||
                item.Country.Contains(SearchQuery, System.StringComparison.OrdinalIgnoreCase));
        
        foreach (var item in filtered)
        {
            FilteredTravelItems.Add(item);
        }
    }

    private void LoadWowData()
    {
        // Kyoto - Cultural Serenity
        _allTravelItems.Add(new TravelItem(
            Title: "Kyoto",
            Country: "JAPAN",
            Price: "$1,200",
            ImageUrl: "https://images.pexels.com/photos/402028/pexels-photo-402028.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=2",
            Description: "Where ancient temples meet cherry blossoms.",
            Rating: 4.9,
            ReviewCount: 3420,
            VisitorAvatars: new[] {
                "https://i.pravatar.cc/150?img=1",
                "https://i.pravatar.cc/150?img=5",
                "https://i.pravatar.cc/150?img=9"
            },
            Category: "Cultural",
            ColorTint: "#FFB84D",
            WeatherTemp: "24°C",
            WeatherCondition: "Mist",
            LocalTime: "14:30 JST",
            BestSeason: "Spring",
            GalleryImages: new[] {
                "https://images.pexels.com/photos/2070033/pexels-photo-2070033.jpeg?auto=compress&cs=tinysrgb&w=600",
                "https://images.pexels.com/photos/2506923/pexels-photo-2506923.jpeg?auto=compress&cs=tinysrgb&w=600",
                "https://images.pexels.com/photos/3408353/pexels-photo-3408353.jpeg?auto=compress&cs=tinysrgb&w=600"
            },
            Activities: new[] {
                "Tea Ceremony",
                "Bamboo Forest Walk",
                "Fushimi Inari Shrine",
                "Geisha District Tour"
            }
        ));

        // Santorini - Romantic Paradise
        _allTravelItems.Add(new TravelItem(
            Title: "Santorini",
            Country: "GREECE",
            Price: "$1,800",
            ImageUrl: "https://images.pexels.com/photos/161815/santorini-oia-greece-water-161815.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=2",
            Description: "Whitewashed dreams above the Aegean Sea.",
            Rating: 4.8,
            ReviewCount: 5280,
            VisitorAvatars: new[] {
                "https://i.pravatar.cc/150?img=12",
                "https://i.pravatar.cc/150?img=23",
                "https://i.pravatar.cc/150?img=31"
            },
            Category: "Romantic",
            ColorTint: "#FF9966",
            WeatherTemp: "28°C",
            WeatherCondition: "Clear",
            LocalTime: "09:15 EEST",
            BestSeason: "Summer",
            GalleryImages: new[] {
                "https://images.pexels.com/photos/1010657/pexels-photo-1010657.jpeg?auto=compress&cs=tinysrgb&w=600",
                "https://images.pexels.com/photos/2506923/pexels-photo-2506923.jpeg?auto=compress&cs=tinysrgb&w=600",
                "https://images.pexels.com/photos/3408353/pexels-photo-3408353.jpeg?auto=compress&cs=tinysrgb&w=600"
            },
            Activities: new[] {
                "Sunset in Oia",
                "Wine Tasting",
                "Caldera Cruise",
                "Red Beach Visit"
            }
        ));

        // Reykjavik - Nordic Wonder
        _allTravelItems.Add(new TravelItem(
            Title: "Reykjavik",
            Country: "ICELAND",
            Price: "$1,650",
            ImageUrl: "https://images.pexels.com/photos/2387873/pexels-photo-2387873.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=2",
            Description: "Where fire and ice dance under the aurora.",
            Rating: 4.7,
            ReviewCount: 2890,
            VisitorAvatars: new[] {
                "https://i.pravatar.cc/150?img=14",
                "https://i.pravatar.cc/150?img=28",
                "https://i.pravatar.cc/150?img=33"
            },
            Category: "Adventure",
            ColorTint: "#4DA6FF",
            WeatherTemp: "2°C",
            WeatherCondition: "Snow",
            LocalTime: "06:45 GMT",
            BestSeason: "Winter",
            GalleryImages: new[] {
                "https://images.pexels.com/photos/3408353/pexels-photo-3408353.jpeg?auto=compress&cs=tinysrgb&w=600",
                "https://images.pexels.com/photos/2506923/pexels-photo-2506923.jpeg?auto=compress&cs=tinysrgb&w=600",
                "https://images.pexels.com/photos/1010657/pexels-photo-1010657.jpeg?auto=compress&cs=tinysrgb&w=600"
            },
            Activities: new[] {
                "Northern Lights",
                "Blue Lagoon Spa",
                "Golden Circle Tour",
                "Glacier Hiking"
            }
        ));

        // Banff - Mountain Majesty
        _allTravelItems.Add(new TravelItem(
            Title: "Banff",
            Country: "CANADA",
            Price: "$950",
            ImageUrl: "https://images.pexels.com/photos/417074/pexels-photo-417074.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=2",
            Description: "Turquoise lakes cradled by emerald peaks.",
            Rating: 4.9,
            ReviewCount: 4150,
            VisitorAvatars: new[] {
                "https://i.pravatar.cc/150?img=16",
                "https://i.pravatar.cc/150?img=20",
                "https://i.pravatar.cc/150?img=25"
            },
            Category: "Nature",
            ColorTint: "#66CC99",
            WeatherTemp: "15°C",
            WeatherCondition: "Partly Cloudy",
            LocalTime: "11:20 MST",
            BestSeason: "Summer",
            GalleryImages: new[] {
                "https://images.pexels.com/photos/2506923/pexels-photo-2506923.jpeg?auto=compress&cs=tinysrgb&w=600",
                "https://images.pexels.com/photos/3408353/pexels-photo-3408353.jpeg?auto=compress&cs=tinysrgb&w=600",
                "https://images.pexels.com/photos/1010657/pexels-photo-1010657.jpeg?auto=compress&cs=tinysrgb&w=600"
            },
            Activities: new[] {
                "Lake Louise Kayaking",
                "Gondola Ride",
                "Wildlife Safari",
                "Hot Springs Soak"
            }
        ));

        // Machu Picchu - Lost Wonder
        _allTravelItems.Add(new TravelItem(
            Title: "Machu Picchu",
            Country: "PERU",
            Price: "$2,100",
            ImageUrl: "https://images.pexels.com/photos/5952571/pexels-photo-5952571.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=2",
            Description: "Ancient stones whisper Incan secrets in the clouds.",
            Rating: 4.8,
            ReviewCount: 6720,
            VisitorAvatars: new[] {
                "https://i.pravatar.cc/150?img=18",
                "https://i.pravatar.cc/150?img=22",
                "https://i.pravatar.cc/150?img=27"
            },
            Category: "Historical",
            ColorTint: "#CC9966",
            WeatherTemp: "18°C",
            WeatherCondition: "Fog",
            LocalTime: "07:00 PET",
            BestSeason: "Fall",
            GalleryImages: new[] {
                "https://images.pexels.com/photos/3408353/pexels-photo-3408353.jpeg?auto=compress&cs=tinysrgb&w=600",
                "https://images.pexels.com/photos/1010657/pexels-photo-1010657.jpeg?auto=compress&cs=tinysrgb&w=600",
                "https://images.pexels.com/photos/2506923/pexels-photo-2506923.jpeg?auto=compress&cs=tinysrgb&w=600"
            },
            Activities: new[] {
                "Sunrise Viewing",
                "Inca Trail Hiking",
                "Huayna Picchu Climb",
                "Sacred Valley Tour"
            }
        ));

        FilterItems();
    }
}
