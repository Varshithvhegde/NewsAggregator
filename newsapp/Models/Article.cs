namespace newsapp.Models;

using CommunityToolkit.Mvvm.ComponentModel;

/// <summary>
/// Represents a news article from RSS feeds.
/// This model is used across all platforms (iOS, Android, Windows, WebAssembly, macOS, Linux).
/// </summary>
public partial class Article : ObservableObject
{
    /// <summary>
    /// Unique identifier for the article (typically URL).
    /// </summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>
    /// Article title - primary display text.
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Article description or summary.
    /// </summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// URL to the full article.
    /// </summary>
    public string Url { get; init; } = string.Empty;

    /// <summary>
    /// URL to the article's featured image.
    /// </summary>
    public string? ImageUrl { get; init; }

    /// <summary>
    /// Publication date of the article.
    /// </summary>
    public DateTime PublishedAt { get; init; }

    /// <summary>
    /// News source name (e.g., "New York Times", "BBC").
    /// </summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>
    /// Author of the article (may be null for some sources).
    /// </summary>
    public string? Author { get; init; }

    /// <summary>
    /// Category of the article (Technology, Business, etc.).
    /// </summary>
    public NewsCategory Category { get; init; } = NewsCategory.General;

    /// <summary>
    /// Whether the article is bookmarked/favorited.
    /// This is transient and not persisted to RSS feeds.
    /// </summary>
    [ObservableProperty]
    private bool isBookmarked;

    /// <summary>
    /// Returns a human-readable time difference (e.g., "2 hours ago").
    /// </summary>
    public string GetTimeAgo()
    {
        var now = DateTime.UtcNow;
        var diff = now - PublishedAt.ToUniversalTime();

        return diff.TotalSeconds < 60
            ? "just now"
            : diff.TotalMinutes < 60
            ? $"{(int)diff.TotalMinutes}m ago"
            : diff.TotalHours < 24
            ? $"{(int)diff.TotalHours}h ago"
            : diff.TotalDays < 7
            ? $"{(int)diff.TotalDays}d ago"
            : diff.TotalDays < 30
            ? $"{(int)(diff.TotalDays / 7)}w ago"
            : $"{(int)(diff.TotalDays / 30)}mo ago";
    }
}
