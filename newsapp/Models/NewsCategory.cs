namespace newsapp.Models;

/// <summary>
/// News categories for filtering and organization.
/// </summary>
public enum NewsCategory
{
    /// <summary>
    /// All categories / general news
    /// </summary>
    General,

    /// <summary>
    /// Technology and innovation
    /// </summary>
    Technology,

    /// <summary>
    /// Business and finance
    /// </summary>
    Business,

    /// <summary>
    /// Sports news
    /// </summary>
    Sports,

    /// <summary>
    /// Entertainment and media
    /// </summary>
    Entertainment,

    /// <summary>
    /// Science news
    /// </summary>
    Science,

    /// <summary>
    /// Health and medicine
    /// </summary>
    Health,

    /// <summary>
    /// World news
    /// </summary>
    World,

    /// <summary>
    /// Opinion and analysis
    /// </summary>
    Opinion
}

/// <summary>
/// Extension methods for NewsCategory
/// </summary>
public static class NewsCategoryExtensions
{
    /// <summary>
    /// Gets a display name for the category.
    /// </summary>
    public static string GetDisplayName(this NewsCategory category) => category switch
    {
        NewsCategory.General => "All",
        NewsCategory.Technology => "Technology",
        NewsCategory.Business => "Business",
        NewsCategory.Sports => "Sports",
        NewsCategory.Entertainment => "Entertainment",
        NewsCategory.Science => "Science",
        NewsCategory.Health => "Health",
        NewsCategory.World => "World",
        NewsCategory.Opinion => "Opinion",
        _ => "All"
    };

    /// <summary>
    /// Gets all categories excluding General
    /// </summary>
    public static NewsCategory[] GetFilterCategories() => new[]
    {
        NewsCategory.Technology,
        NewsCategory.Business,
        NewsCategory.Sports,
        NewsCategory.Entertainment,
        NewsCategory.Science,
        NewsCategory.Health,
    };
}
