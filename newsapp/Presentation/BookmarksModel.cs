using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using newsapp.Models;
using newsapp.Services;

namespace newsapp.Presentation;

/// <summary>
/// View model for displaying saved/bookmarked articles.
/// </summary>
public partial class BookmarksModel : ObservableObject
{
    private readonly IBookmarkService _bookmarkService;
    private readonly ILogger<BookmarksModel> _logger;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private ObservableCollection<Article> bookmarkedArticles = new();

    public BookmarksModel(IBookmarkService bookmarkService, ILogger<BookmarksModel> logger)
    {
        _bookmarkService = bookmarkService;
        _logger = logger;
    }

    /// <summary>
    /// Loads bookmarked articles from storage.
    /// </summary>
    [RelayCommand]
    public async Task LoadBookmarksAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var bookmarks = await _bookmarkService.GetBookmarkedArticlesAsync();

            BookmarkedArticles.Clear();
            foreach (var article in bookmarks)
            {
                BookmarkedArticles.Add(article);
            }

            if (!BookmarkedArticles.Any())
            {
                ErrorMessage = "No bookmarks yet. Save articles to view them here.";
            }

            _logger.LogInformation("Loaded {Count} bookmarks", BookmarkedArticles.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading bookmarks");
            ErrorMessage = "Failed to load bookmarks.";
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Removes a bookmark.
    /// </summary>
    [RelayCommand]
    public async Task RemoveBookmarkAsync(Article article)
    {
        try
        {
            await _bookmarkService.RemoveBookmarkAsync(article.Id);
            BookmarkedArticles.Remove(article);
            _logger.LogInformation("Removed bookmark: {Title}", article.Title);

            if (!BookmarkedArticles.Any())
            {
                ErrorMessage = "No bookmarks yet. Save articles to view them here.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing bookmark");
            ErrorMessage = "Failed to remove bookmark.";
        }
    }

    /// <summary>
    /// Clears all bookmarks.
    /// </summary>
    [RelayCommand]
    public async Task ClearAllBookmarksAsync()
    {
        try
        {
            await _bookmarkService.ClearBookmarksAsync();
            BookmarkedArticles.Clear();
            ErrorMessage = "No bookmarks yet. Save articles to view them here.";
            _logger.LogInformation("Cleared all bookmarks");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing bookmarks");
            ErrorMessage = "Failed to clear bookmarks.";
        }
    }
}
