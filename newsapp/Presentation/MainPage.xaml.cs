using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Media.Animation;
using newsapp.Models;

namespace newsapp.Presentation;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        System.Diagnostics.Debug.WriteLine("[MainPage] Constructor called");
        this.InitializeComponent();
        this.Loaded += MainPage_Loaded;
        System.Diagnostics.Debug.WriteLine("[MainPage] Constructor completed");
    }

    private void MainPage_Loaded(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine($"[MainPage] Loaded event fired");
        System.Diagnostics.Debug.WriteLine($"[MainPage] DataContext: {this.DataContext?.GetType().Name ?? "null"}");
        
        // Start entrance animation
        CardEntranceStoryboard?.Begin();

        // Wire up search textbox event
        if (SearchBox != null)
        {
            SearchBox.TextChanged += SearchBox_TextChanged;
        }
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (this.DataContext is MainModel model && SearchBox != null)
        {
            System.Diagnostics.Debug.WriteLine($"[MainPage] SearchBox text changed: '{SearchBox.Text}'");
            _ = model.SearchCommand.ExecuteAsync(SearchBox.Text);
        }
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        
        System.Diagnostics.Debug.WriteLine($"[MainPage] OnNavigatedTo called");
        
        try
        {
            // Wait for DataContext to be set
            await Task.Delay(100);
            
            System.Diagnostics.Debug.WriteLine($"[MainPage] DataContext type: {this.DataContext?.GetType().Name ?? "null"}");
            
            if (this.DataContext is MainModel model)
            {
                System.Diagnostics.Debug.WriteLine($"[MainPage] Got MainModel from DataContext");
                System.Diagnostics.Debug.WriteLine($"[MainPage] About to load articles");
                await model.LoadArticlesCommand.ExecuteAsync(null);
                System.Diagnostics.Debug.WriteLine($"[MainPage] Articles loaded: {model.Articles.Count}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[MainPage] ERROR: DataContext is not MainModel");
                
                // Fallback: try to get from services
                if (Application.Current is App app && app.Host != null)
                {
                    System.Diagnostics.Debug.WriteLine($"[MainPage] Trying fallback - getting MainModel from services");
                    var mainModel = app.Host.Services.GetService<MainModel>();
                    if (mainModel != null)
                    {
                        this.DataContext = mainModel;
                        System.Diagnostics.Debug.WriteLine($"[MainPage] Set MainModel as DataContext from services");
                        await mainModel.LoadArticlesCommand.ExecuteAsync(null);
                        System.Diagnostics.Debug.WriteLine($"[MainPage] Articles loaded: {mainModel.Articles.Count}");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"[MainPage] ERROR: Could not get MainModel from services");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[MainPage] EXCEPTION in OnNavigatedTo: {ex}");
        }
    }

    // Hover animation for article cards
    private void ArticleCard_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        if (sender is Border border)
        {
            var scaleAnimation = new DoubleAnimation
            {
                To = 1.03,
                Duration = TimeSpan.FromMilliseconds(200),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            var storyboard = new Storyboard();
            Storyboard.SetTarget(scaleAnimation, border);
            Storyboard.SetTargetProperty(scaleAnimation, "(UIElement.RenderTransform).(ScaleTransform.ScaleX)");
            storyboard.Children.Add(scaleAnimation);

            var scaleYAnimation = new DoubleAnimation
            {
                To = 1.03,
                Duration = TimeSpan.FromMilliseconds(200),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            Storyboard.SetTarget(scaleYAnimation, border);
            Storyboard.SetTargetProperty(scaleYAnimation, "(UIElement.RenderTransform).(ScaleTransform.ScaleY)");
            storyboard.Children.Add(scaleYAnimation);

            border.RenderTransform = new Microsoft.UI.Xaml.Media.ScaleTransform
            {
                CenterX = border.ActualWidth / 2,
                CenterY = border.ActualHeight / 2
            };

            storyboard.Begin();
        }
    }

    private void ArticleCard_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        if (sender is Border border)
        {
            var scaleAnimation = new DoubleAnimation
            {
                To = 1.0,
                Duration = TimeSpan.FromMilliseconds(200),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            var storyboard = new Storyboard();
            Storyboard.SetTarget(scaleAnimation, border);
            Storyboard.SetTargetProperty(scaleAnimation, "(UIElement.RenderTransform).(ScaleTransform.ScaleX)");
            storyboard.Children.Add(scaleAnimation);

            var scaleYAnimation = new DoubleAnimation
            {
                To = 1.0,
                Duration = TimeSpan.FromMilliseconds(200),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            Storyboard.SetTarget(scaleYAnimation, border);
            Storyboard.SetTargetProperty(scaleYAnimation, "(UIElement.RenderTransform).(ScaleTransform.ScaleY)");
            storyboard.Children.Add(scaleYAnimation);

            storyboard.Begin();
        }
    }

    private void BookmarkButton_Tapped(object sender, Microsoft.UI.Xaml.Input.TappedRoutedEventArgs e)
    {
        // Stop the tap from bubbling up to the ArticleCard_Tapped handler
        e.Handled = true;
    }

    private void ArticleCard_Tapped(object sender, Microsoft.UI.Xaml.Input.TappedRoutedEventArgs e)
    {
        if (sender is Border border && border.DataContext is Article article)
        {
            System.Diagnostics.Debug.WriteLine($"[MainPage] Article card tapped: {article.Title}");
            Frame.Navigate(typeof(ArticleDetailPage), article);
        }
    }
}