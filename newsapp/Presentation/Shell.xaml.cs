using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.Extensions.DependencyInjection;

namespace newsapp.Presentation;

public sealed partial class Shell : UserControl
{
    public Shell()
    {
        System.Diagnostics.Debug.WriteLine("[Shell] Constructor called");
        this.InitializeComponent();
        this.Loaded += Shell_Loaded;
        System.Diagnostics.Debug.WriteLine("[Shell] Constructor completed");
    }

    private void Shell_Loaded(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("[Shell] Shell_Loaded event fired");
        System.Diagnostics.Debug.WriteLine($"[Shell] DataContext type: {this.DataContext?.GetType().Name ?? "null"}");
        
        // Navigate to MainPage directly using Frame
        System.Diagnostics.Debug.WriteLine("[Shell] Navigating Frame to MainPage");
        ContentFrame.Navigate(typeof(MainPage), null, new SlideNavigationTransitionInfo { Effect = SlideNavigationTransitionEffect.FromRight });
        System.Diagnostics.Debug.WriteLine("[Shell] Frame navigation completed");
        
        if (this.DataContext is ShellModel shellModel)
        {
            shellModel.SetActivePage("Main");
        }
    }

    private void OnNewsTabTapped(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine($"[Shell] OnNewsTabTapped");
        ContentFrame.Navigate(typeof(MainPage), null, new SlideNavigationTransitionInfo { Effect = SlideNavigationTransitionEffect.FromLeft });
        
        if (this.DataContext is ShellModel shellModel)
        {
            shellModel.SetActivePage("Main");
        }
    }

    private void OnBookmarksTabTapped(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine($"[Shell] OnBookmarksTabTapped");
        ContentFrame.Navigate(typeof(BookmarksPage), null, new SlideNavigationTransitionInfo { Effect = SlideNavigationTransitionEffect.FromRight });
        
        if (this.DataContext is ShellModel shellModel)
        {
            shellModel.SetActivePage("Bookmarks");
        }
    }
}