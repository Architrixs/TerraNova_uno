using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TerraNova.Models;

namespace TerraNova.Presentation;

public partial class DetailModel : ObservableObject
{
    private readonly INavigator _navigator;
    
    [ObservableProperty]
    private TravelItem? _currentItem;

    public DetailModel(INavigator navigator, TravelItem item)
    {
        _navigator = navigator;
        CurrentItem = item;
        System.Diagnostics.Debug.WriteLine($"DetailModel created with item: {item?.Title}");
    }

    [RelayCommand]
    private async Task GoBack()
    {
        await _navigator.NavigateBackAsync(this);
    }
}
