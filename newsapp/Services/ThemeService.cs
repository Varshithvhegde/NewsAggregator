namespace newsapp.Services;

/// <summary>
/// Service for managing application theme (light/dark mode).
/// Provides cross-platform theme support.
/// </summary>
public interface IThemeService
{
    /// <summary>
    /// Gets or sets the current theme. If null, uses system theme.
    /// </summary>
    bool? IsDarkMode { get; set; }

    /// <summary>
    /// Gets whether dark mode is currently active (considering system theme).
    /// </summary>
    bool IsCurrentlyDarkMode { get; }

    /// <summary>
    /// Event raised when theme changes.
    /// </summary>
    event Action? ThemeChanged;

    /// <summary>
    /// Toggles between light and dark theme.
    /// </summary>
    void ToggleTheme();

    /// <summary>
    /// Resets to system theme.
    /// </summary>
    void UseSystemTheme();

    /// <summary>
    /// Applies the theme to the application.
    /// </summary>
    void ApplyTheme();
}

/// <summary>
/// Implementation of IThemeService using local preferences.
/// </summary>
public class ThemeService : IThemeService
{
    private readonly ILogger<ThemeService> _logger;
    private bool? _isDarkMode;
    private const string ThemePreferenceKey = "newsapp_theme";
    private readonly string _themePreferenceFile;

    public ThemeService(ILogger<ThemeService> logger)
    {
        _logger = logger;

        // Get platform-specific storage path for theme preference
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var newsappFolder = Path.Combine(appDataPath, "newsapp");
        
        if (!Directory.Exists(newsappFolder))
            Directory.CreateDirectory(newsappFolder);

        _themePreferenceFile = Path.Combine(newsappFolder, "theme.txt");
        LoadThemePreference();
    }

    public bool? IsDarkMode
    {
        get => _isDarkMode;
        set
        {
            if (_isDarkMode == value)
                return;

            _isDarkMode = value;
            SaveThemePreference();
            ApplyTheme();
            ThemeChanged?.Invoke();
            _logger.LogInformation("Theme changed to: {Theme}", value == null ? "System" : (value.Value ? "Dark" : "Light"));
        }
    }

    public bool IsCurrentlyDarkMode
    {
        get
        {
            if (_isDarkMode.HasValue)
                return _isDarkMode.Value;

            // Use system theme
            return Application.Current.RequestedTheme == ApplicationTheme.Dark;
        }
    }

    public event Action? ThemeChanged;

    public void ToggleTheme()
    {
        if (_isDarkMode == null)
        {
            // If using system theme, switch to explicit theme based on current system theme
            IsDarkMode = !IsCurrentlyDarkMode;
        }
        else
        {
            // Toggle the explicit theme
            IsDarkMode = !_isDarkMode.Value;
        }
    }

    public void UseSystemTheme()
    {
        IsDarkMode = null;
    }

    public void ApplyTheme()
    {
        try
        {
            if (_isDarkMode.HasValue && _isDarkMode.Value)
            {
                Application.Current.RequestedTheme = ApplicationTheme.Dark;
            }
            else if (_isDarkMode.HasValue)
            {
                Application.Current.RequestedTheme = ApplicationTheme.Light;
            }
            // else: _isDarkMode is null, keep current system theme

            _logger.LogInformation("Theme applied: {CurrentTheme}", Application.Current.RequestedTheme);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error applying theme");
        }
    }

    private void LoadThemePreference()
    {
        try
        {
            if (File.Exists(_themePreferenceFile))
            {
                var value = File.ReadAllText(_themePreferenceFile).Trim();
                if (value == "true")
                {
                    _isDarkMode = true;
                    _logger.LogInformation("Loaded theme preference: Dark");
                    return;
                }
                else if (value == "false")
                {
                    _isDarkMode = false;
                    _logger.LogInformation("Loaded theme preference: Light");
                    return;
                }
            }

            _isDarkMode = null; // Use system theme by default
            _logger.LogInformation("No theme preference found, using system theme");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading theme preference");
            _isDarkMode = null;
        }
    }

    private void SaveThemePreference()
    {
        try
        {
            if (_isDarkMode == null)
            {
                if (File.Exists(_themePreferenceFile))
                    File.Delete(_themePreferenceFile);
            }
            else
            {
                File.WriteAllText(_themePreferenceFile, _isDarkMode.Value.ToString());
            }

            _logger.LogInformation("Saved theme preference: {Theme}", _isDarkMode);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving theme preference");
        }
    }
}
