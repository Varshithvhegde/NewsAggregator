using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using newsapp.Models;
using newsapp.Services;
using Windows.System;
using Windows.ApplicationModel.DataTransfer;

namespace newsapp.Presentation;

/// <summary>
/// View model for displaying a single article in detail view.
/// </summary>
public partial class ArticleDetailModel : ObservableObject
{
    private readonly IBookmarkService _bookmarkService;
    private readonly ILogger<ArticleDetailModel> _logger;

    [ObservableProperty]
    private Article article = new();

    public ArticleDetailModel(IBookmarkService bookmarkService, ILogger<ArticleDetailModel> logger)
    {
        _bookmarkService = bookmarkService;
        _logger = logger;
    }

    /// <summary>
    /// Toggles bookmark for the current article.
    /// </summary>
    [RelayCommand]
    public async Task ToggleBookmarkAsync()
    {
        try
        {
            var isNowBookmarked = await _bookmarkService.ToggleBookmarkAsync(Article);
            Article.IsBookmarked = isNowBookmarked;
            _logger.LogInformation("Toggled bookmark for: {Title}", Article.Title);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error toggling bookmark");
        }
    }

    /// <summary>
    /// Opens the article URL in the browser.
    /// </summary>
    [RelayCommand]
    public async Task OpenInBrowserAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Article.Url))
            {
                _logger.LogWarning("Article URL is empty");
                return;
            }

            _logger.LogInformation("Opening article URL: {Url}", Article.Url);
            if (Uri.TryCreate(Article.Url, UriKind.Absolute, out var uri))
            {
                await Launcher.LaunchUriAsync(uri);
                _logger.LogInformation("Successfully launched URI");
            }
            else
            {
                _logger.LogError("Invalid URI format: {Url}", Article.Url);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error opening URL in browser");
        }
    }

    /// <summary>
    /// Shares the article using platform-specific sharing.
    /// </summary>
    [RelayCommand]
    public async Task ShareArticleAsync()
    {
        try
        {
            var title = Article.Title;
            var message = $"{title}\n\n{Article.Url}";

            _logger.LogInformation("Shared article: {Title}", title);
            // Platform-specific implementation would go here
            // For now, copy to clipboard like Copy URL
            await CopyUrlAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sharing article");
        }
    }

    /// <summary>
    /// Copies the article URL to clipboard.
    /// </summary>
    [RelayCommand]
    public async Task CopyUrlAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Article.Url))
            {
                _logger.LogWarning("Article URL is empty, cannot copy");
                return;
            }

            _logger.LogInformation("Copying URL to clipboard: {Url}", Article.Url);
            
            var dataPackage = new DataPackage();
            dataPackage.SetText(Article.Url);
            Clipboard.SetContent(dataPackage);
            
            _logger.LogInformation("Successfully copied URL to clipboard");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error copying to clipboard");
        }
    }
}
