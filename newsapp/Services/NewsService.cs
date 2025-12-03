using System.Xml.Linq;
using newsapp.Models;

namespace newsapp.Services;

/// <summary>
/// Service for fetching and parsing news articles from various sources.
/// Handles RSS feed parsing, HTTP requests, caching, and error scenarios.
/// Cross-platform compatible for iOS, Android, Windows, WebAssembly, macOS, and Linux.
/// </summary>
public interface INewsService
{
    /// <summary>
    /// Gets articles from the specified category.
    /// </summary>
    Task<IEnumerable<Article>> GetArticlesAsync(NewsCategory category = NewsCategory.General, CancellationToken ct = default);

    /// <summary>
    /// Gets all available articles regardless of category.
    /// </summary>
    Task<IEnumerable<Article>> GetAllArticlesAsync(CancellationToken ct = default);

    /// <summary>
    /// Searches articles by title or description.
    /// </summary>
    Task<IEnumerable<Article>> SearchArticlesAsync(string query, CancellationToken ct = default);

    /// <summary>
    /// Clears the article cache.
    /// </summary>
    void ClearCache();

    /// <summary>
    /// Gets the last error message if any operation failed.
    /// </summary>
    string? GetLastError();
}

/// <summary>
/// Implementation of INewsService with RSS feed parsing and local caching.
/// </summary>
public class NewsService : INewsService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<NewsService> _logger;

    // RSS feed sources - can be configured per category
    private static readonly Dictionary<NewsCategory, string> FeedUrls = new()
    {
        { NewsCategory.General, "https://rss.nytimes.com/services/xml/rss/nyt/HomePage.xml" },
        { NewsCategory.Technology, "https://rss.nytimes.com/services/xml/rss/nyt/Technology.xml" },
        { NewsCategory.Business, "https://rss.nytimes.com/services/xml/rss/nyt/Business.xml" },
        { NewsCategory.Sports, "https://rss.nytimes.com/services/xml/rss/nyt/Sports.xml" },
        { NewsCategory.Entertainment, "https://rss.nytimes.com/services/xml/rss/nyt/Entertainment.xml" },
        { NewsCategory.Science, "https://rss.nytimes.com/services/xml/rss/nyt/Science.xml" },
        { NewsCategory.Health, "https://rss.nytimes.com/services/xml/rss/nyt/Health.xml" },
        { NewsCategory.World, "https://feeds.bbci.co.uk/news/world/rss.xml" },
        { NewsCategory.Opinion, "https://rss.nytimes.com/services/xml/rss/nyt/Opinion.xml" },
    };

    private Dictionary<NewsCategory, (List<Article> articles, DateTime cachedAt)> _cache = new();
    private string? _lastError;
    private const int CacheDurationMinutes = 15;

    public NewsService(HttpClient httpClient, ILogger<NewsService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IEnumerable<Article>> GetArticlesAsync(NewsCategory category = NewsCategory.General, CancellationToken ct = default)
    {
        try
        {
            _lastError = null;
            System.Diagnostics.Debug.WriteLine($"[NewsService] GetArticlesAsync called for category: {category}");

            // Check cache first
            if (_cache.TryGetValue(category, out var cached))
            {
                if ((DateTime.UtcNow - cached.cachedAt).TotalMinutes < CacheDurationMinutes)
                {
                    _logger.LogInformation("Returning cached articles for category {Category}", category);
                    System.Diagnostics.Debug.WriteLine($"[NewsService] Returning {cached.articles.Count} cached articles");
                    return cached.articles;
                }
            }

            // Fetch fresh data
            if (!FeedUrls.TryGetValue(category, out var feedUrl))
            {
                feedUrl = FeedUrls[NewsCategory.General];
                System.Diagnostics.Debug.WriteLine($"[NewsService] Category {category} not found, using General feed");
            }

            System.Diagnostics.Debug.WriteLine($"[NewsService] Fetching from: {feedUrl}");
            var articles = await FetchArticlesFromFeedAsync(feedUrl, category, ct);
            
            System.Diagnostics.Debug.WriteLine($"[NewsService] Successfully fetched {articles.Count} articles");
            
            // Deduplicate by ID
            articles = articles.GroupBy(a => a.Id).Select(g => g.First()).ToList();
            System.Diagnostics.Debug.WriteLine($"[NewsService] After deduplication: {articles.Count} articles");
            
            // Cache the results
            _cache[category] = (articles.ToList(), DateTime.UtcNow);

            return articles;
        }
        catch (Exception ex)
        {
            _lastError = $"Error fetching articles: {ex.Message}";
            System.Diagnostics.Debug.WriteLine($"[NewsService] ERROR: {ex}");
            _logger.LogError(ex, "Error fetching articles for category {Category}", category);
            
            // Return cached articles if available, even if expired
            if (_cache.TryGetValue(category, out var expired))
            {
                _logger.LogInformation("Returning expired cached articles due to error");
                return expired.articles;
            }

            return Enumerable.Empty<Article>();
        }
    }

    public async Task<IEnumerable<Article>> GetAllArticlesAsync(CancellationToken ct = default)
    {
        try
        {
            _lastError = null;
            var allArticles = new List<Article>();

            // Fetch from primary source
            var mainFeed = await GetArticlesAsync(NewsCategory.General, ct);
            allArticles.AddRange(mainFeed);

            return allArticles;
        }
        catch (Exception ex)
        {
            _lastError = $"Error fetching all articles: {ex.Message}";
            _logger.LogError(ex, "Error fetching all articles");
            return Enumerable.Empty<Article>();
        }
    }

    public async Task<IEnumerable<Article>> SearchArticlesAsync(string query, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
                return Enumerable.Empty<Article>();

            _lastError = null;
            var allArticles = await GetAllArticlesAsync(ct);

            var normalizedQuery = query.ToLowerInvariant();
            var results = allArticles.Where(a =>
                a.Title.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase) ||
                a.Description.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase) ||
                a.Source.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase)
            ).GroupBy(a => a.Id).Select(g => g.First()).ToList();

            return results;
        }
        catch (Exception ex)
        {
            _lastError = $"Error searching articles: {ex.Message}";
            _logger.LogError(ex, "Error searching articles with query: {Query}", query);
            return Enumerable.Empty<Article>();
        }
    }

    public void ClearCache()
    {
        _cache.Clear();
        _logger.LogInformation("Article cache cleared");
    }

    public string? GetLastError() => _lastError;

    /// <summary>
    /// Fetches and parses articles from an RSS feed URL.
    /// </summary>
    private async Task<List<Article>> FetchArticlesFromFeedAsync(string feedUrl, NewsCategory category, CancellationToken ct)
    {
        System.Diagnostics.Debug.WriteLine($"[FetchArticlesFromFeedAsync] Fetching feed from {feedUrl}");
        _logger.LogInformation("Fetching feed from {FeedUrl}", feedUrl);

        try
        {
            System.Diagnostics.Debug.WriteLine($"[FetchArticlesFromFeedAsync] Sending HTTP request...");
            var response = await _httpClient.GetAsync(feedUrl, ct);
            
            System.Diagnostics.Debug.WriteLine($"[FetchArticlesFromFeedAsync] Response status: {response.StatusCode}");
            response.EnsureSuccessStatusCode();

            var xmlContent = await response.Content.ReadAsStringAsync(ct);
            System.Diagnostics.Debug.WriteLine($"[FetchArticlesFromFeedAsync] Received {xmlContent.Length} bytes of XML");
            
            var articles = ParseRssFeed(xmlContent, category);

            System.Diagnostics.Debug.WriteLine($"[FetchArticlesFromFeedAsync] Parsed {articles.Count} articles from feed");
            _logger.LogInformation("Parsed {ArticleCount} articles from feed", articles.Count);
            return articles;
        }
        catch (HttpRequestException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[FetchArticlesFromFeedAsync] HTTP error: {ex.Message}");
            _logger.LogError(ex, "HTTP error fetching feed from {FeedUrl}", feedUrl);
            throw;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[FetchArticlesFromFeedAsync] Error parsing feed: {ex.Message}");
            _logger.LogError(ex, "Error parsing feed from {FeedUrl}", feedUrl);
            throw;
        }
    }

    /// <summary>
    /// Parses RSS/Atom feed XML and extracts article data.
    /// </summary>
    private List<Article> ParseRssFeed(string xmlContent, NewsCategory category)
    {
        var articles = new List<Article>();

        try
        {
            var doc = XDocument.Parse(xmlContent);
            var items = doc.Descendants("item").ToList();

            if (!items.Any())
            {
                // Try Atom format
                items = doc.Descendants("{http://www.w3.org/2005/Atom}entry").ToList();
                if (items.Any())
                    return ParseAtomFeed(doc, category);
            }

            foreach (var item in items)
            {
                try
                {
                    var title = item.Element("title")?.Value ?? string.Empty;
                    var description = item.Element("description")?.Value ?? string.Empty;
                    var link = item.Element("link")?.Value ?? string.Empty;
                    var pubDate = item.Element("pubDate")?.Value ?? DateTime.UtcNow.ToString();
                    var author = item.Element("author")?.Value;

                    // Extract image from description HTML or media content
                    var imageUrl = ExtractImageUrl(item, description);

                    // Clean HTML from description
                    var cleanedDescription = StripHtmlTags(description);

                    if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(link))
                        continue;

                    var article = new Article
                    {
                        Id = link,
                        Title = title.Trim(),
                        Description = cleanedDescription.Trim(),
                        Url = link.Trim(),
                        ImageUrl = imageUrl,
                        PublishedAt = ParseDate(pubDate),
                        Source = "New York Times",
                        Author = author?.Trim(),
                        Category = category
                    };

                    articles.Add(article);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error parsing individual item from feed");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing RSS feed XML");
            throw;
        }

        return articles;
    }

    /// <summary>
    /// Parses Atom feed format.
    /// </summary>
    private List<Article> ParseAtomFeed(XDocument doc, NewsCategory category)
    {
        var articles = new List<Article>();
        var ns = XNamespace.Get("http://www.w3.org/2005/Atom");

        var entries = doc.Descendants(ns + "entry");

        foreach (var entry in entries)
        {
            try
            {
                var title = entry.Element(ns + "title")?.Value ?? string.Empty;
                var summary = entry.Element(ns + "summary")?.Value ?? string.Empty;
                var link = entry.Element(ns + "link")?.Attribute("href")?.Value ?? string.Empty;
                var published = entry.Element(ns + "published")?.Value ?? DateTime.UtcNow.ToString();
                var author = entry.Element(ns + "author")?.Element(ns + "name")?.Value;

                var imageUrl = ExtractImageUrlFromAtom(entry);

                var article = new Article
                {
                    Id = link,
                    Title = title.Trim(),
                    Description = StripHtmlTags(summary).Trim(),
                    Url = link.Trim(),
                    ImageUrl = imageUrl,
                    PublishedAt = ParseDate(published),
                    Source = "News Source",
                    Author = author?.Trim(),
                    Category = category
                };

                articles.Add(article);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error parsing Atom entry");
            }
        }

        return articles;
    }

    /// <summary>
    /// Extracts image URL from RSS item, prioritizing media:content elements.
    /// </summary>
    private string? ExtractImageUrl(XElement item, string description)
    {
        // Try media:content first (common in RSS)
        var mediaContent = item.Element("{http://search.yahoo.com/mrss/}content");
        if (mediaContent?.Attribute("url")?.Value is string { Length: > 0 } url)
            return url;

        // Try media:thumbnail
        var mediaThumbnail = item.Element("{http://search.yahoo.com/mrss/}thumbnail");
        if (mediaThumbnail?.Attribute("url")?.Value is string { Length: > 0 } thumbUrl)
            return thumbUrl;

        // Try to extract from description HTML
        var imgMatch = System.Text.RegularExpressions.Regex.Match(
            description,
            @"<img[^>]*src=""([^""]+)""",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        return imgMatch.Success ? imgMatch.Groups[1].Value : null;
    }

    /// <summary>
    /// Extracts image URL from Atom entry.
    /// </summary>
    private string? ExtractImageUrlFromAtom(XElement entry)
    {
        var ns = XNamespace.Get("http://www.w3.org/2005/Atom");
        var mediaNamespace = XNamespace.Get("http://search.yahoo.com/mrss/");

        var thumbnail = entry.Element(mediaNamespace + "thumbnail");
        return thumbnail?.Attribute("url")?.Value;
    }

    /// <summary>
    /// Removes HTML tags from text.
    /// </summary>
    private string StripHtmlTags(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        var regex = new System.Text.RegularExpressions.Regex("<[^>]*>");
        return regex.Replace(text, string.Empty);
    }

    /// <summary>
    /// Parses date string in various formats.
    /// </summary>
    private DateTime ParseDate(string dateStr)
    {
        if (string.IsNullOrWhiteSpace(dateStr))
            return DateTime.UtcNow;

        // Try standard formats
        if (DateTime.TryParse(dateStr, out var date))
            return date;

        // Return current time if parsing fails
        _logger.LogWarning("Could not parse date: {DateStr}", dateStr);
        return DateTime.UtcNow;
    }
}
