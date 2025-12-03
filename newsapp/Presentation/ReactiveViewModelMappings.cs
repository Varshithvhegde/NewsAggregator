namespace newsapp.Presentation;

/// <summary>
/// Maps ViewModels to Views using the Uno Navigation system.
/// </summary>
public static class ReactiveViewModelMappings
{
    /// <summary>
    /// This dictionary maps ViewModel types to View types for navigation.
    /// </summary>
    public static Dictionary<Type, Type> ViewModelMappings { get; } = new()
    {
        { typeof(ShellModel), typeof(Shell) },
        { typeof(MainModel), typeof(MainPage) },
        { typeof(BookmarksModel), typeof(BookmarksPage) },
        { typeof(ArticleDetailModel), typeof(ArticleDetailPage) }
    };
}
