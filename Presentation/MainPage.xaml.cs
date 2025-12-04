using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
using TerraNova.Models;
using Uno.Extensions.Navigation;
using Microsoft.UI.Xaml.Media;

namespace TerraNova.Presentation;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
    }
    
    private void ExploreButton_Click(object sender, RoutedEventArgs e)
    {
        var item = (sender as FrameworkElement)?.DataContext as TravelItem;
        if (item is null) return;

        var container = MainFlipView.ContainerFromItem(item) as FlipViewItem;
        if (container is null) return;
        
        var image = FindVisualChild<Image>(container, "HeroImage");
        if (image is null) return;

#if __ANDROID__ || __IOS__
        ConnectedAnimationService.GetForCurrentView().PrepareToAnimate("HeroImage", image);
#endif

        this.Navigator().NavigateRouteAsync(this, "Detail", data: item);
    }
    
    private void FavoriteButton_Click(object sender, RoutedEventArgs e)
    {
        var item = (sender as FrameworkElement)?.DataContext as TravelItem;
        var viewModel = this.DataContext as MainModel;
        if (item is null || viewModel is null || !viewModel.ToggleFavoriteCommand.CanExecute(item)) return;

        viewModel.ToggleFavoriteCommand.Execute(item);
    }

    private static T? FindVisualChild<T>(DependencyObject? parent, string? name = null) where T : FrameworkElement
    {
        if (parent is null) return null;

        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T namedChild && (name is null || namedChild.Name == name))
            {
                return namedChild;
            }
            
            var result = FindVisualChild<T>(child, name);
            if (result is not null) return result;
        }

        return null;
    }
}


