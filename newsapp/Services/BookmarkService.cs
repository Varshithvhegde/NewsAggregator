using System.Text.Json;
using newsapp.Models;

namespace newsapp.Services;

/// <summary>
/// Service for managing locally stored bookmarks across all platforms.
/// Provides persistence for bookmarked articles.
/// </summary>
public interface IBookmarkService
{
    /// <summary>
    /// Gets all bookmarked articles.
    /// </summary>
    Task<IEnumerable<Article>> GetBookmarkedArticlesAsync();

    /// <summary>
    /// Toggles bookmark status for an article.
    /// </summary>
    Task<bool> ToggleBookmarkAsync(Article article);

    /// <summary>
    /// Checks if an article is bookmarked.
    /// </summary>
    Task<bool> IsBookmarkedAsync(string articleId);

    /// <summary>
    /// Removes a bookmarked article.
    /// </summary>
    Task RemoveBookmarkAsync(string articleId);

    /// <summary>
    /// Clears all bookmarks.
    /// </summary>
    Task ClearBookmarksAsync();
}

/// <summary>
/// Implementation of IBookmarkService using local file storage.
/// Cross-platform compatible.
/// </summary>
public class BookmarkService : IBookmarkService
{
    private readonly ILogger<BookmarkService> _logger;
    private readonly string _bookmarksFile;
    private Dictionary<string, Article> _bookmarks = new();

    public BookmarkService(ILogger<BookmarkService> logger)
    {
        _logger = logger;

        // Get platform-specific storage path
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var newsappFolder = Path.Combine(appDataPath, "newsapp");
        
        if (!Directory.Exists(newsappFolder))
            Directory.CreateDirectory(newsappFolder);

        _bookmarksFile = Path.Combine(newsappFolder, "bookmarks.json");
    }

    public async Task<IEnumerable<Article>> GetBookmarkedArticlesAsync()
    {
        try
        {
            await LoadBookmarksAsync();
            return _bookmarks.Values.ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading bookmarks");
            return Enumerable.Empty<Article>();
        }
    }

    public async Task<bool> ToggleBookmarkAsync(Article article)
    {
        try
        {
            await LoadBookmarksAsync();

            if (_bookmarks.ContainsKey(article.Id))
            {
                _bookmarks.Remove(article.Id);
                await SaveBookmarksAsync();
                _logger.LogInformation("Removed bookmark: {ArticleId}", article.Id);
                return false;
            }
            else
            {
                article.IsBookmarked = true;
                _bookmarks[article.Id] = article;
                await SaveBookmarksAsync();
                _logger.LogInformation("Added bookmark: {ArticleId}", article.Id);
                return true;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error toggling bookmark");
            throw;
        }
    }

    public async Task<bool> IsBookmarkedAsync(string articleId)
    {
        try
        {
            await LoadBookmarksAsync();
            return _bookmarks.ContainsKey(articleId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking bookmark status");
            return false;
        }
    }

    public async Task RemoveBookmarkAsync(string articleId)
    {
        try
        {
            await LoadBookmarksAsync();
            if (_bookmarks.Remove(articleId))
            {
                await SaveBookmarksAsync();
                _logger.LogInformation("Removed bookmark: {ArticleId}", articleId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing bookmark");
            throw;
        }
    }

    public async Task ClearBookmarksAsync()
    {
        try
        {
            _bookmarks.Clear();
            await SaveBookmarksAsync();
            _logger.LogInformation("Cleared all bookmarks");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing bookmarks");
            throw;
        }
    }

    private async Task LoadBookmarksAsync()
    {
        try
        {
            if (!File.Exists(_bookmarksFile))
                return;

            var json = await File.ReadAllTextAsync(_bookmarksFile);
            if (string.IsNullOrEmpty(json))
                return;

            var articles = JsonSerializer.Deserialize<List<Article>>(json, GetJsonOptions());
            if (articles != null)
            {
                _bookmarks = articles.ToDictionary(a => a.Id, a => a);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading bookmarks from file");
            _bookmarks.Clear();
        }
    }

    private async Task SaveBookmarksAsync()
    {
        try
        {
            var json = JsonSerializer.Serialize(_bookmarks.Values.ToList(), GetJsonOptions());
            await File.WriteAllTextAsync(_bookmarksFile, json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving bookmarks to file");
            throw;
        }
    }

    private JsonSerializerOptions GetJsonOptions() => new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new System.Text.Json.Serialization.JsonStringEnumConverter()
        }
    };
}
