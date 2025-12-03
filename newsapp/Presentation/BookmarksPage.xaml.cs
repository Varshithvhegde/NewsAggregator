using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace newsapp.Presentation;

public sealed partial class BookmarksPage : Page
{
    public BookmarksPage()
    {
        this.InitializeComponent();
        this.Loaded += BookmarksPage_Loaded;
    }

    private void BookmarksPage_Loaded(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine($"[BookmarksPage] Loaded event fired");
        System.Diagnostics.Debug.WriteLine($"[BookmarksPage] DataContext type: {this.DataContext?.GetType().Name ?? "null"}");

        // If DataContext is not set, get it from services
        if (this.DataContext == null || this.DataContext is not BookmarksModel)
        {
            System.Diagnostics.Debug.WriteLine("[BookmarksPage] DataContext not set, resolving from services");
            if (Application.Current is App app && app.Host != null)
            {
                var bookmarksModel = app.Host.Services.GetService<BookmarksModel>();
                if (bookmarksModel != null)
                {
                    this.DataContext = bookmarksModel;
                    System.Diagnostics.Debug.WriteLine("[BookmarksPage] Set BookmarksModel as DataContext");
                    
                    // Subscribe to collection changes to update empty state visibility
                    bookmarksModel.BookmarkedArticles.CollectionChanged += (s, e) => UpdateEmptyStateVisibility();
                    bookmarksModel.PropertyChanged += (s, e) =>
                    {
                        if (e.PropertyName == nameof(BookmarksModel.IsLoading))
                        {
                            UpdateEmptyStateVisibility();
                        }
                    };
                }
            }
        }

        UpdateEmptyStateVisibility();

        // Start entrance animation
        PageEntranceStoryboard?.Begin();
    }

    private void UpdateEmptyStateVisibility()
    {
        if (this.DataContext is BookmarksModel model && EmptyStatePanel != null)
        {
            // Show empty state only when NOT loading and articles collection is empty
            bool shouldShowEmpty = !model.IsLoading && model.BookmarkedArticles.Count == 0;
            EmptyStatePanel.Visibility = shouldShowEmpty ? Visibility.Visible : Visibility.Collapsed;
            System.Diagnostics.Debug.WriteLine($"[BookmarksPage] UpdateEmptyStateVisibility: IsLoading={model.IsLoading}, Count={model.BookmarkedArticles.Count}, Visible={shouldShowEmpty}");
        }
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        System.Diagnostics.Debug.WriteLine($"[BookmarksPage] OnNavigatedTo called");

        try
        {
            if (this.DataContext is BookmarksModel model)
            {
                System.Diagnostics.Debug.WriteLine($"[BookmarksPage] Loading bookmarks");
                await model.LoadBookmarksCommand.ExecuteAsync(null);
                System.Diagnostics.Debug.WriteLine($"[BookmarksPage] Bookmarks loaded: {model.BookmarkedArticles.Count}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[BookmarksPage] ERROR: DataContext is not BookmarksModel");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[BookmarksPage] Exception: {ex}");
        }
    }
}