using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using newsapp.Models;
using newsapp.Services;
using Microsoft.UI.Xaml.Data;

namespace newsapp.Presentation;

[Bindable]
public partial class MainModel : ObservableObject
{
    private readonly INewsService _newsService;
    private readonly IBookmarkService _bookmarkService;
    private readonly ILogger<MainModel> _logger;

    [ObservableProperty]
    private NewsCategory selectedCategory = NewsCategory.General;

    [ObservableProperty]
    private string searchQuery = string.Empty;

    [ObservableProperty]
    private bool isLoading;

    partial void OnIsLoadingChanged(bool value)
    {
        OnPropertyChanged(nameof(HasArticles));
    }

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isSearching;

    [ObservableProperty]
    private ObservableCollection<Article> articles = new();

    [ObservableProperty]
    private ObservableCollection<NewsCategory> categories = new();

    public bool HasArticles => Articles.Count > 0 && !IsLoading;

    public MainModel(INewsService newsService, IBookmarkService bookmarkService, ILogger<MainModel> logger)
    {
        _newsService = newsService;
        _bookmarkService = bookmarkService;
        _logger = logger;

        // Initialize categories
        var cats = NewsCategoryExtensions.GetFilterCategories();
        foreach (var cat in cats)
        {
            Categories.Add(cat);
        }
    }

    [RelayCommand]
    public async Task LoadArticlesAsync()
    {
        System.Diagnostics.Debug.WriteLine($"[MainModel] LoadArticlesAsync called");
        _logger.LogInformation("Loading articles for category: {Category}", SelectedCategory);
        IsLoading = true;
        ErrorMessage = null;

        try
        {
            IEnumerable<Article> loadedArticles;

            if (IsSearching && !string.IsNullOrWhiteSpace(SearchQuery))
            {
                System.Diagnostics.Debug.WriteLine($"[MainModel] Searching for: {SearchQuery}");
                loadedArticles = await _newsService.SearchArticlesAsync(SearchQuery);

                if (!loadedArticles.Any())
                {
                    ErrorMessage = $"No articles found for \"{SearchQuery}\"";
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[MainModel] Loading articles for category: {SelectedCategory}");
                loadedArticles = await _newsService.GetArticlesAsync(SelectedCategory);

                if (!loadedArticles.Any())
                {
                    ErrorMessage = _newsService.GetLastError() ?? "No articles available.";
                    System.Diagnostics.Debug.WriteLine($"[MainModel] No articles loaded. Error: {ErrorMessage}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[MainModel] Loaded {loadedArticles.Count()} articles");
                }
            }

            // Update article collection and bookmark status
            Articles.Clear();
            foreach (var article in loadedArticles)
            {
                article.IsBookmarked = await _bookmarkService.IsBookmarkedAsync(article.Id);
                Articles.Add(article);
            }
            System.Diagnostics.Debug.WriteLine($"[MainModel] Articles collection updated with {Articles.Count} items");
            OnPropertyChanged(nameof(HasArticles));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[MainModel] Exception in LoadArticlesAsync: {ex}");
            _logger.LogError(ex, "Error loading articles");
            ErrorMessage = _newsService.GetLastError() ?? "Failed to load articles.";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task SelectCategoryAsync(NewsCategory category)
    {
        if (SelectedCategory == category)
            return;

        _logger.LogInformation("Selecting category: {Category}", category);
        SelectedCategory = category;
        IsSearching = false;
        SearchQuery = string.Empty;
        await LoadArticlesAsync();
    }

    [RelayCommand]
    public async Task SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            await ClearSearchAsync();
            return;
        }

        _logger.LogInformation("Searching for: {Query}", query);
        SearchQuery = query;
        IsSearching = true;
        await Task.Delay(300); // Debounce
        await LoadArticlesAsync();
    }

    [RelayCommand]
    public async Task ClearSearchAsync()
    {
        IsSearching = false;
        SearchQuery = string.Empty;
        ErrorMessage = null;
        await LoadArticlesAsync();
    }

    [RelayCommand]
    public async Task ToggleBookmarkAsync(Article article)
    {
        try
        {
            var newState = await _bookmarkService.ToggleBookmarkAsync(article);
            article.IsBookmarked = newState;
            _logger.LogInformation("Toggled bookmark for: {Title}", article.Title);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error toggling bookmark");
            ErrorMessage = "Failed to bookmark article.";
        }
    }
}