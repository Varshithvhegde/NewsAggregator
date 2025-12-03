using newsapp.Models;
using System.Globalization;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace newsapp.Helpers;

/// <summary>
/// Converts DateTime to "time ago" format (e.g., "2 hours ago").
/// </summary>
public class TimeAgoConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is not DateTime dateTime)
            return "just now";

        var article = new Article { PublishedAt = dateTime };
        return article.GetTimeAgo();
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts NewsCategory to display name.
/// </summary>
public class CategoryDisplayConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is NewsCategory category)
            return category.GetDisplayName();

        return "All";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts NewsCategory to category color brush.
/// </summary>
public class CategoryColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is not NewsCategory category)
            return Application.Current.Resources["PrimaryBrush"];

        // Return different colors based on category - using theme resources
        var resourceKey = category switch
        {
            NewsCategory.Technology => "PrimaryBrush",
            NewsCategory.Business => "SecondaryBrush",
            NewsCategory.Sports => "TertiaryBrush",
            NewsCategory.Entertainment => "PrimaryContainerBrush",
            NewsCategory.Science => "SecondaryContainerBrush",
            NewsCategory.Health => "ErrorBrush",
            _ => "SurfaceVariantBrush"
        };

        return Application.Current.Resources.TryGetValue(resourceKey, out var brush) 
            ? brush 
            : Application.Current.Resources["SurfaceVariantBrush"];
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts bookmark status to heart icon.
/// </summary>
public class BookmarkIconConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        return (bool)value ? "❤️" : "🤍";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts bookmark status to color.
/// </summary>
public class BookmarkColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if ((bool)value)
            return Application.Current.Resources.TryGetValue("ErrorBrush", out var errorBrush) 
                ? errorBrush 
                : Application.Current.Resources["PrimaryBrush"];
        
        return Application.Current.Resources.TryGetValue("OnSurfaceVariantBrush", out var variantBrush) 
            ? variantBrush 
            : Application.Current.Resources["OnSurfaceVariantBrush"];
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts null/empty collection to visibility.
/// </summary>
public class EmptyCollectionToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is System.Collections.ICollection collection)
            return collection.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts non-null value to visibility.
/// </summary>
public class NotNullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        return value != null ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotImplementedException();
}
/// <summary>
/// Converts boolean to opacity for UI elements
/// </summary>
public class BoolToOpacityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is bool isActive)
        {
            return isActive ? 1.0 : 0.5;
        }
        return 0.5;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts boolean to font weight for active/inactive states
/// </summary>
public class BoolToFontWeightConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is bool isActive)
        {
            return isActive ? Microsoft.UI.Text.FontWeights.SemiBold : Microsoft.UI.Text.FontWeights.Normal;
        }
        return Microsoft.UI.Text.FontWeights.Normal;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts boolean to color brush for active/inactive states
/// </summary>
public class BoolToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is bool isActive)
        {
            return isActive
                ? Application.Current.Resources["PrimaryBrush"] as SolidColorBrush
                : Application.Current.Resources["OnSurfaceVariantBrush"] as SolidColorBrush;
        }
        return Application.Current.Resources["OnSurfaceVariantBrush"] as SolidColorBrush;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Inverts boolean for visibility binding
/// </summary>
public class InvertedBoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is bool boolValue)
        {
            return boolValue ? Visibility.Collapsed : Visibility.Visible;
        }
        return Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}