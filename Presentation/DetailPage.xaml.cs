using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System;

namespace TerraNova.Presentation;

public sealed partial class DetailPage : Page
{
    public DetailPage()
    {
        this.InitializeComponent();
        // The Loaded event is now handled by OnNavigatedTo
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

#if __ANDROID__ || __IOS__
        var animation = ConnectedAnimationService.GetForCurrentView().GetAnimation("HeroImage");
        if (animation != null)
        {
            animation.Completed += (s, e) => AnimateContentIn();
            animation.TryStart(HeroImage);
        }
        else
        {
            // If there's no animation, just animate the content
            AnimateContentIn();
        }
#else
        // On other platforms, just animate the content directly
        AnimateContentIn();
#endif
    }

    private void AnimateContentIn()
    {
        var storyboard = new Storyboard();
        var delay = 0;

        foreach (var element in new FrameworkElement[] { TitleSection, WeatherDashboard, StorySection, GallerySection, ActivitiesSection })
        {
            var fadeAnimation = new DoubleAnimation
            {
                To = 1,
                Duration = new Duration(TimeSpan.FromMilliseconds(600)),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                BeginTime = TimeSpan.FromMilliseconds(delay)
            };
            Storyboard.SetTarget(fadeAnimation, element);
            Storyboard.SetTargetProperty(fadeAnimation, "Opacity");
            storyboard.Children.Add(fadeAnimation);

            var slideAnimation = new DoubleAnimation
            {
                To = 0,
                Duration = new Duration(TimeSpan.FromMilliseconds(600)),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                BeginTime = TimeSpan.FromMilliseconds(delay)
            };
            Storyboard.SetTarget(slideAnimation, element.RenderTransform);
            Storyboard.SetTargetProperty(slideAnimation, "Y");
            storyboard.Children.Add(slideAnimation);

            delay += 100;
        }

        storyboard.Begin();
    }
}


