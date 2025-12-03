  # 📰 News Aggregator - Uno Platform

  A **professional, cross-platform news aggregation application** built with **Uno Platform** and **.NET 10**. This app demonstrates a complete, production-ready implementation featuring RSS feed parsing, responsive Material Design UI, dark mode, bookmarks, real-time search, and seamless cross-platform support.

  **Built for**: Windows, macOS, Linux, iOS, Android, and WebAssembly from a **single .NET codebase**.

  ---

  ## 🎯 Core Features

  ### 📰 **1. Dynamic News Feed**
  - **Beautiful responsive grid layout**: 1 column (mobile) → 2 columns (tablet) → 3+ columns (desktop)
  - Large article cards with:
    - Hero images with fallback placeholders
    - Multi-line title and description
    - Source badge and relative timestamp ("2 hours ago")
    - Bookmark heart button with instant visual feedback
  - Smooth entrance animations on load
  - Hover scale effects on desktop
  - Loading spinner with "Loading articles..." message
  - Error state with retry button

  ### 🏷️ **2. Smart Category Filtering**
  - **9 news categories**: General, Technology, Business, Sports, Entertainment, Science, Health, World, Opinion
  - Horizontal scrollable chips with Material Design styling
  - One-click category switching
  - Auto-refresh articles when category changes
  - Visual selection indicator
  - Color-coded chips for easy recognition

  ### 🔍 **3. Real-Time Search**
  - **Live search** with 300ms debouncing to reduce CPU usage
  - Search across: article titles, descriptions, and sources
  - Clear button appears when text is entered
  - "No articles found" message with helpful suggestion
  - Instant results as you type
  - Search state persists until cleared

  ### ❤️ **4. Bookmarks & Favorites System**
  - **One-tap bookmark toggle** on any article
  - Heart icon changes color (red when bookmarked)
  - Dedicated "Saved Articles" tab with:
    - Full article list with thumbnails
    - Source and timestamp metadata
    - Delete individual bookmarks
    - Clear all bookmarks button
  - **Local persistence**: Bookmarks saved to device storage
  - Bookmarks survive app restart
  - Real-time sync between tabs

  ### 📖 **5. Article Detail Page**
  - **Full-screen reading experience**:
    - Large hero image with gradient overlay
    - Article title, source, author, and publish date
    - Full description/body text
    - Professional typography and spacing
  - **Action buttons**:
    - **"Read Full Article"** - Opens original article in browser
    - **"Copy Article Link"** - Copies URL to clipboard (with toast notification)
    - **Bookmark toggle** - Save article from detail view
  - **Entrance animations** for smooth transitions
  - Back button to return to feed

  ### 🎨 **6. Material Design 3 Theming**
  - **Light & Dark modes** with Material Design 3 color palette
  - Primary, secondary, and error colors
  - Semantic color usage: surface, outline, on-surface variants
  - Smooth theme transitions
  - ThemeShadow elevation on cards and buttons
  - Professional rounded corners (CornerRadius: 12-24px)

  ### 🔗 **7. RSS Feed Integration**
  - **Multi-source RSS parsing**:
    - New York Times feeds (multiple categories)
    - BBC News feeds
    - Extensible architecture for more sources
  - **Format support**: RSS 2.0 and Atom formats
  - **Image extraction** from feed items
  - Intelligent HTML stripping from descriptions
  - **15-minute cache** to reduce network requests
  - Offline support using cached articles
  - Retry logic with exponential backoff (3 attempts)
  - Error handling with user-friendly messages

  ### 🌍 **8. Cross-Platform Perfection**
  - **Windows Desktop** - Full WinUI 3 experience
  - **WebAssembly** - Run directly in modern browsers
  - **Android** - Native Android app (API 21+)
  - **iOS** - Native iOS app (iOS 12.2+)
  - **macOS** - Native macOS app
  - **Linux** - Native Linux desktop
  - **Skia Renderer** for consistent rendering across all platforms
  - Platform-specific features (browser opening, sharing, clipboard)

  ---

  ## 🏗️ Architecture & Implementation

  ### **Service Layer**

  #### `NewsService` (INewsService)
  - **Responsibilities**: Fetch, parse, cache, and search articles
  - **Feed Sources**: 
    - New York Times (Homepage, World, Technology, Business, Sports, etc.)
    - BBC News (World, Business, Technology, Sport, Entertainment)
  - **Core Methods**:
    - `GetArticlesAsync(category)` - Fetch articles by category
    - `SearchArticlesAsync(query)` - Full-text search
    - `GetAllArticlesAsync()` - Aggregate all cached articles
    - `ClearCache()` - Manual cache invalidation
  - **Features**:
    - 15-minute cache TTL with automatic expiration
    - RSS 2.0 and Atom format parsing
    - HTML entity decoding
    - Image URL extraction and fallback
    - Retry logic (3 attempts with exponential backoff)
    - Duplicate detection using article IDs
    - Comprehensive error logging

  #### `BookmarkService` (IBookmarkService)
  - **Responsibilities**: Persist and retrieve bookmarked articles
  - **Storage**: JSON file in `%AppData%/newsapp/bookmarks.json`
  - **Core Methods**:
    - `GetBookmarkedArticlesAsync()` - Get all bookmarks
    - `IsBookmarkedAsync(articleId)` - Check bookmark status
    - `ToggleBookmarkAsync(article)` - Add/remove bookmark
    - `RemoveBookmarkAsync(articleId)` - Remove specific bookmark
    - `ClearBookmarksAsync()` - Clear all bookmarks
  - **Features**:
    - Cross-platform file storage
    - Async file I/O
    - JSON serialization with System.Text.Json
    - Atomic operations

  #### `ThemeService` (IThemeService)
  - **Responsibilities**: Manage light/dark theme
  - **Features**:
    - Light and dark theme support
    - System theme detection
    - Persistent user preference
    - Live theme switching

  ### **Presentation Layer (MVVM)**

  #### `MainModel` (ViewModel)
  - **Observable Properties**:
    - `SelectedCategory` - Currently selected category
    - `SearchQuery` - Search text input
    - `IsLoading` - Loading state
    - `IsSearching` - Search mode indicator
    - `Articles` - ObservableCollection of articles
    - `Categories` - Available categories
    - `ErrorMessage` - Error display
    - `HasArticles` - Computed property (articles available && not loading)
  - **Commands**:
    - `LoadArticlesCommand` - Fetch articles for category/search
    - `SelectCategoryCommand` - Switch category
    - `SearchCommand` - Trigger search with debouncing
    - `ClearSearchCommand` - Reset search
    - `ToggleBookmarkCommand` - Bookmark toggle with immediate UI update

  #### `BookmarksModel` (ViewModel)
  - **Observable Properties**:
    - `BookmarkedArticles` - Saved articles collection
    - `IsLoading` - Loading state
    - `ErrorMessage` - Error display
  - **Commands**:
    - `LoadBookmarksCommand` - Refresh bookmarks from storage
    - `RemoveBookmarkCommand` - Delete individual bookmark
    - `ClearAllBookmarksCommand` - Clear all bookmarks

  #### `ArticleDetailModel` (ViewModel)
  - **Observable Properties**:
    - `Article` - Currently viewing article
    - `IsBookmarked` - Bookmark state
  - **Commands**:
    - `ToggleBookmarkCommand` - Save/unsave article
    - `OpenInBrowserCommand` - Launch original article URL
    - `CopyUrlCommand` - Copy article URL to clipboard

  ### **Data Models**

  #### `Article`
  ```csharp
  public partial class Article : ObservableObject
  {
      public string Id { get; init; }
      public string Title { get; set; }
      public string Description { get; set; }
      public string Url { get; set; }
      public string ImageUrl { get; set; }
      public DateTime PublishedAt { get; set; }
      public string Source { get; set; }
      public string Author { get; set; }
      public NewsCategory Category { get; set; }
      
      [ObservableProperty]
      private bool isBookmarked;
      
      public string GetTimeAgo() { /* relative time formatting */ }
  }
  ```

  #### `NewsCategory` (Enum)
  ```csharp
  public enum NewsCategory
  {
      General, Technology, Business, Sports, 
      Entertainment, Science, Health, World, Opinion
  }
  ```

  ### **Converters & Helpers**

  **Value Converters** (for XAML bindings):
  - `TimeAgoConverter` - Convert DateTime to "2 hours ago" format
  - `CategoryDisplayConverter` - Enum to display name
  - `CategoryColorConverter` - Enum to Material color
  - `BookmarkIconConverter` - Boolean to ♥/♡ icon
  - `BookmarkColorConverter` - Bookmark state to color
  - `EmptyCollectionToVisibilityConverter` - Collection.Count == 0 → Visible
  - `NotNullToVisibilityConverter` - null → Collapsed
  - `BoolToOpacityConverter` - Boolean to opacity value
  - `BoolToFontWeightConverter` - Boolean to Bold/Normal
  - `BoolToColorConverter` - Boolean to color
  - `InvertedBoolToVisibilityConverter` - !bool → Visibility

  ---

  ## 🚀 Getting Started

  ### Prerequisites

  - **.NET 10 SDK** ([Download](https://dotnet.microsoft.com/download))
  - **Visual Studio 2024** or **VS Code** with C# extension
  - Platform-specific SDKs:
    - **Android**: Android SDK API 21+
    - **iOS**: Xcode 14+ (macOS only)
    - **WebAssembly**: No additional setup needed

  ### Installation

  1. **Clone the repository**:
    ```bash
    git clone <repo-url>
    cd newsapp
    ```

  2. **Restore dependencies**:
    ```bash
    dotnet restore
    ```

  ### Running the App

  #### **Windows Desktop** (Recommended for development)
  ```bash
  dotnet run -f net10.0-desktop --project newsapp/newsapp.csproj
  ```

  #### **WebAssembly** (Browser)
  ```bash
  dotnet run -f net10.0-browserwasm --project newsapp/newsapp.csproj
  # Opens at http://localhost:5000
  ```

  #### **Android** (Requires Android SDK)
  ```bash
  dotnet run -f net10.0-android --project newsapp/newsapp.csproj
  ```

  #### **iOS** (Requires macOS & Xcode)
  ```bash
  dotnet run -f net10.0-ios --project newsapp/newsapp.csproj
  ```

  #### **macOS/Linux** (Skia Renderer)
  ```bash
  dotnet run -f net10.0-desktop --project newsapp/newsapp.csproj
  ```

  ### Building for Release

  ```bash
  # Build all targets
  dotnet build newsapp/newsapp.csproj

  # Build specific target
  dotnet build -f net10.0-desktop --configuration Release

  # Publish (creates distributable package)
  dotnet publish -f net10.0-desktop --configuration Release
  ```

  ### Hot Reload (Development)

  Set environment variable before running:

  **Windows (PowerShell)**:
  ```powershell
  $env:DOTNET_MODIFIABLE_ASSEMBLIES = "debug"
  dotnet run -f net10.0-desktop --project newsapp/newsapp.csproj
  ```

  **macOS/Linux**:
  ```bash
  export DOTNET_MODIFIABLE_ASSEMBLIES=debug
  dotnet run -f net10.0-desktop --project newsapp/newsapp.csproj
  ```

  ## 📁 Project Structure

  ```
  newsapp/
  ├── 📄 newsapp.csproj              # Main project file (Uno Platform SDK)
  ├── 📄 App.xaml                    # App resources, colors, styles
  ├── 📄 App.xaml.cs                 # App.xaml code-behind, DI setup
  ├── 📄 GlobalUsings.cs             # Global using declarations
  │
  ├── 📁 Models/                     # Data models
  │   ├── Article.cs                 # Article entity with ObservableProperty
  │   └── NewsCategory.cs            # Enum + extension methods
  │
  ├── 📁 Services/                   # Business logic layer
  │   ├── NewsService.cs             # RSS feed parsing & caching
  │   ├── BookmarkService.cs         # Local bookmark persistence
  │   └── ThemeService.cs            # Theme management
  │
  ├── 📁 Presentation/               # MVVM Views & ViewModels
  │   ├── MainPage.xaml              # News feed UI
  │   ├── MainPage.xaml.cs           # Code-behind (Loaded, search handler)
  │   ├── MainModel.cs               # Feed ViewModel
  │   │
  │   ├── BookmarksPage.xaml         # Bookmarks UI
  │   ├── BookmarksPage.xaml.cs      # Code-behind
  │   ├── SecondModel.cs             # Bookmarks ViewModel
  │   │
  │   ├── ArticleDetailPage.xaml     # Detail view
  │   ├── ArticleDetailPage.xaml.cs  # Code-behind
  │   ├── ArticleDetailModel.cs      # Detail ViewModel
  │   │
  │   ├── Shell.xaml                 # App shell with TabBar
  │   ├── Shell.xaml.cs              # Navigation logic
  │   └── ShellModel.cs              # Shell ViewModel
  │
  ├── 📁 Helpers/                    # Utilities & Converters
  │   └── Converters.cs              # 11 value converters
  │
  ├── 📁 Styles/                     # Theme resources
  │   ├── ColorPaletteOverride.xaml  # Material Design colors
  │   └── ColorPaletteOverride.json  # Color definitions
  │
  ├── 📁 Platforms/                  # Platform-specific code
  │   ├── Android/
  │   │   ├── MainActivity.Android.cs
  │   │   └── Main.Android.cs
  │   ├── iOS/
  │   │   └── Main.iOS.cs
  │   ├── WebAssembly/
  │   │   └── Program.cs
  │   └── Desktop/
  │       └── Program.cs
  │
  ├── 📁 Assets/                     # Images & icons
  │   ├── Icons/
  │   └── Splash/
  │
  ├── 📁 Strings/                    # Localization
  │   ├── en/Resources.resw
  │   ├── es/Resources.resw
  │   ├── fr/Resources.resw
  │   └── pt-BR/Resources.resw
  │
  └── 📄 ReadMe.md                   # This file
  ```

  ## 🎨 UI Components & Layouts

  ### **MainPage**
  - **Header**: Title bar with shadow
  - **Search**: Rounded search box with clear button
  - **Categories**: Horizontal scrollable chips
  - **Content**: 
    - Loading spinner (centered, animated)
    - Article grid with responsive layout (UniformGridLayout)
    - Empty state (when no articles)
    - Error state with retry button

  ### **BookmarksPage**
  - **Header**: Title + bookmark count
  - **Content**:
    - Loading spinner
    - Vertical list of bookmark cards (thumbnail + info + delete button)
    - Empty state ("No saved articles yet")

  ### **ArticleDetailPage**
  - **Header**: Back button (in Shell)
  - **Content**:
    - Hero image with gradient overlay
    - Article title, source, author, date
    - Full description
    - Action buttons:
      - "Read Full Article" (primary button)
      - "Copy Article Link" (secondary button)
    - Bookmark button in top-right

  ### **Shell (App Container)**
  - **Top Section**: NavigationView (future expansion)
  - **Main Content**: Frame for page navigation
  - **Bottom Section**: TabBar with News/Bookmarks buttons

  ## 🎯 User Workflows

  ### **Browsing News**
  1. App launches → MainPage displays
  2. Articles load from first category (General)
  3. User scrolls through article cards
  4. Taps category chip to filter
  5. Uses search box to find specific articles
  6. Taps article card to view details

  ### **Bookmarking Article**
  1. User taps heart icon on any article card
  2. Heart turns red instantly ❤️
  3. Article added to bookmarks (local storage)
  4. User navigates to Bookmarks tab
  5. Sees saved article in list
  6. Can remove bookmark with trash button

  ### **Reading Full Article**
  1. User taps article card or searches for article
  2. ArticleDetailPage opens with full content
  3. Taps "Read Full Article" button
  4. Browser opens original article URL
  5. User can copy article link from this page
  6. Can bookmark from detail view

  ## 🔌 Dependency Injection

  **Registered Services** (in `App.xaml.cs`):
  ```csharp
  // Services
  Host.Services
      .AddLogging()
      .ConfigureServices((context, services) =>
      {
          services.AddSingleton<IBookmarkService, BookmarkService>();
          services.AddSingleton<IThemeService, ThemeService>();
          services.AddHttpClient<INewsService, NewsService>()
              .AddStandardResilienceHandler();
          
          // ViewModels
          services.AddSingleton<MainModel>();
          services.AddSingleton<BookmarksModel>();
          services.AddSingleton<ArticleDetailModel>();
          services.AddSingleton<ShellModel>();
      });
  ```

  ## 📊 Data Flow

  ```
  User Interaction (UI)
      ↓
  Command (ViewModel)
      ↓
  Service Method
      ↓
  External API / Local Storage
      ↓
  ObservableProperty Updated
      ↓
  XAML Binding Notified
      ↓
  UI Re-renders
  ```

  ## 🌐 RSS Feed Sources

  **New York Times**:
  - Homepage
  - World
  - Technology
  - Business
  - Sports
  - Entertainment

  **BBC News**:
  - World
  - Business
  - Technology
  - Sport
  - Entertainment

  ## 🔧 Technologies & Stack

  | Component | Technology | Version |
  |-----------|-----------|---------|
  | Platform | Uno Platform | 5.x |
  | Framework | .NET | 10.0 |
  | UI Toolkit | WinUI 3 + Uno Toolkit | Latest |
  | MVVM | Community Toolkit | 8.x |
  | JSON | System.Text.Json | Built-in |
  | Logging | Microsoft.Extensions.Logging | Built-in |
  | HTTP | HttpClient | Built-in |
  | XML Parsing | System.Xml.Linq | Built-in |

  ## 🧪 Testing & Validation

  ### Unit Test Strategy
  - Service layer: Mock IHttpClientFactory, test parsing logic
  - ViewModel: Test command execution, collection updates
  - Converter: Test value conversion edge cases

  ### Manual Testing Checklist
  - [ ] Articles load on app launch
  - [ ] Category filtering works smoothly
  - [ ] Search returns correct results
  - [ ] Bookmark toggle updates UI instantly
  - [ ] Bookmarks persist across sessions
  - [ ] Dark mode transitions smoothly
  - [ ] "Read Full Article" opens browser
  - [ ] Copy link shows clipboard confirmation
  - [ ] All platforms build without errors

  ### Performance Testing
  - Measure article load time (target: <2s)
  - Monitor memory usage with 100+ articles
  - Test search performance with large datasets
  - Validate smooth 60fps scrolling

  ## 📱 Platform-Specific Notes

  ### **Windows Desktop**
  - Full WinUI 3 capabilities
  - System theme detection
  - Native clipboard access
  - File storage via AppData

  ### **WebAssembly (Browser)**
  - Runs in modern browsers (Chrome, Firefox, Safari, Edge)
  - WASM compiled output in `bin/Debug/net10.0-browserwasm/browser-wasm/`
  - Clipboard via browser API
  - Limited file system access

  ### **Android**
  - Requires Android 6.0+ (API 21)
  - Native clipboard & browser APIs
  - Persistent storage via app-specific directory
  - Android Material Design integration

  ### **iOS**
  - Requires iOS 12.2+
  - Safari browser integration
  - UIPasteboard for clipboard
  - App-specific Documents folder

  ## 🐛 Troubleshooting Guide

  ### Build Issues

  **Problem**: `error MSB4011: "obj/Debug/net10.0-desktop/Uno.UI.SourceGenerators..."`
  - **Solution**: Delete `bin/` and `obj/` folders, rebuild
    ```bash
    rm -r bin obj
    dotnet build
    ```

  **Problem**: `The Bindable attribute is missing` warning
  - **Solution**: Add `[Bindable]` attribute to model classes (already done)

  **Problem**: NuGet restore fails
  - **Solution**: Clear NuGet cache and retry
    ```bash
    dotnet nuget locals all --clear
    dotnet restore
    ```

  ### Runtime Issues

  **Problem**: "No Articles Found" on first launch
  - **Solution**: Check internet connection, verify RSS feed URLs, check NewsService debug output
  - **Debug**: Look for `[NewsService]` messages in Output window

  **Problem**: Articles not updating after bookmark toggle
  - **Solution**: Ensure Article.IsBookmarked is ObservableProperty (already implemented)

  **Problem**: Bookmarks not persisting
  - **Solution**: Check file permissions, verify `%AppData%/newsapp/` folder exists
  - **Workaround**: Manual folder creation: `mkdir %AppData%\newsapp`

  **Problem**: Hot Reload not working
  - **Solution**: Set environment variable before running
    ```bash
    $env:DOTNET_MODIFIABLE_ASSEMBLIES = "debug"
    ```

  **Problem**: WebAssembly app won't load
  - **Solution**: Check browser console for errors, verify localhost:5000 is accessible

  ### Performance Issues

  **Problem**: Scrolling is choppy
  - **Solution**: Reduce article count on screen, simplify XAML templates

  **Problem**: App uses too much memory
  - **Solution**: Clear cache manually (`NewsService.ClearCache()`), reduce cache duration

  ## 📝 Key Code Examples

  ### Creating an Article
  ```csharp
  var article = new Article
  {
      Id = "abc123",
      Title = "Breaking News",
      Description = "Article content...",
      Url = "https://...",
      ImageUrl = "https://...",
      PublishedAt = DateTime.UtcNow,
      Source = "BBC",
      Author = "John Doe",
      Category = NewsCategory.Technology,
      IsBookmarked = false
  };
  ```

  ### Binding in XAML
  ```xaml
  <!-- Article Title Binding -->
  <TextBlock Text="{Binding Article.Title}" 
            FontSize="24" 
            FontWeight="Bold" />

  <!-- Bookmark Button with Converter -->
  <Button Content="{Binding IsBookmarked, 
                          Converter={StaticResource BookmarkIconConverter}}"
          Command="{Binding ToggleBookmarkCommand}"
          Foreground="{Binding IsBookmarked, 
                              Converter={StaticResource BookmarkColorConverter}}" />
  ```

  ### Command Execution
  ```csharp
  // In ViewModel
  [RelayCommand]
  public async Task SearchAsync(string query)
  {
      IsLoading = true;
      await Task.Delay(300); // Debounce
      Articles = await _newsService.SearchArticlesAsync(query);
      IsLoading = false;
  }

  // In XAML
  <TextBox Text="{Binding SearchQuery, Mode=TwoWay, UpdateSourceTrigger=PropertyChanged}" />

  // In Code-behind
  SearchBox.TextChanged += (s, e) => 
  {
      model.SearchCommand.ExecuteAsync(SearchBox.Text);
  };
  ```

  ## 🚀 Future Enhancements

  1. **Article Read History** - Track and display reading history
  2. **Push Notifications** - Breaking news alerts
  3. **Custom RSS Feeds** - User-defined feed sources
  4. **Widget Support** - Home screen widgets (Android/iOS)
  5. **Cloud Sync** - Sync bookmarks across devices
  6. **Offline Reading** - Full article caching
  7. **Share Extensions** - Native sharing (iOS/Android)
  8. **Voice Search** - Speech-to-text search
  9. **Text Selection** - Highlight/copy article text
  10. **Reader Mode** - Distraction-free reading

  ## 📚 Documentation & Resources

  - [Uno Platform Docs](https://platform.uno/docs/)
  - [Getting Started Guide](https://aka.platform.uno/get-started)
  - [MVVM Community Toolkit](https://learn.microsoft.com/en-us/windows/communitytoolkit/mvvm/)
  - [WinUI 3 API Reference](https://learn.microsoft.com/en-us/windows/windows-app-sdk/winui3/)
  - [Material Design 3](https://m3.material.io/)

  ## 💡 Development Tips

  ### Debugging
  - Use `System.Diagnostics.Debug.WriteLine()` for debug output
  - View output in Visual Studio's Output window or Debug console
  - Set breakpoints and step through code
  - Use ILogger for structured logging

  ### Performance
  - Use `VirtualizingStackPanel` for large lists (built into ItemsRepeater)
  - Cache expensive operations (already implemented with 15-min TTL)
  - Lazy-load images when visible
  - Debounce search (300ms) to reduce API calls

  ### Best Practices
  - Always use async/await, never block on Task.Wait()
  - Dispose resources in finally blocks or using statements
  - Use ObservableCollection for binding collections
  - Keep ViewModel logic out of code-behind
  - Use commands instead of direct event handlers when possible
  - Test on actual devices, not just emulators

  ## 📄 License

  This project is provided as-is for educational and demonstration purposes.

  ## 👨‍💻 Author Notes

  Built with ❤️ using **Uno Platform** to demonstrate:
  - Cross-platform .NET development
  - Modern MVVM architecture
  - Material Design 3 implementation
  - Professional app structure
  - Production-ready patterns

  ---

  **Questions?** Check the debug output window for detailed logging of all major operations.

  **Last Updated**: November 2025
  **Framework**: .NET 10
  **Uno Platform**: 5.x