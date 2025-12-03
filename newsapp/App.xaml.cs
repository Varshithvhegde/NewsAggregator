using Uno.Resizetizer;
using newsapp.Services;
using newsapp.Presentation;
using Microsoft.Extensions.DependencyInjection;

namespace newsapp;

public partial class App : Application
{
    public App()
    {
        this.InitializeComponent();
        System.Diagnostics.Debug.WriteLine("[App] Constructor called");
    }

    protected Window? MainWindow { get; private set; }
    public IHost? Host { get; private set; }

    protected async override void OnLaunched(LaunchActivatedEventArgs args)
    {
        System.Diagnostics.Debug.WriteLine("[App] OnLaunched started");
        
        try
        {
            var builder = this.CreateBuilder(args)
                .UseToolkitNavigation()
                .Configure(host => host
#if DEBUG
                    .UseEnvironment(Environments.Development)
#endif
                    .UseLogging(configure: (context, logBuilder) =>
                    {
                        logBuilder
                            .SetMinimumLevel(
                                context.HostingEnvironment.IsDevelopment() ?
                                    LogLevel.Information :
                                    LogLevel.Warning)
                            .CoreLogLevel(LogLevel.Warning);
                    }, enableUnoLogging: true)
                    .UseConfiguration(configure: configBuilder =>
                        configBuilder
                            .EmbeddedSource<App>()
                            .Section<AppConfig>()
                    )
                    .UseLocalization()
                    .UseHttp((context, services) =>
                    {
#if DEBUG
                        services.AddTransient<DelegatingHandler, DebugHttpHandler>();
#endif
                    })
                    .ConfigureServices((context, services) =>
                    {
                        System.Diagnostics.Debug.WriteLine("[App] ConfigureServices called");
                        
                        services.AddHttpClient<INewsService, NewsService>();
                        services.AddSingleton<IBookmarkService, BookmarkService>();
                        services.AddSingleton<Services.IThemeService, ThemeService>();
                        
                        // Register views
                        services.AddSingleton<Shell>();
                        services.AddTransient<MainPage>();
                        services.AddTransient<BookmarksPage>();
                        
                        // Register view models
                        services.AddSingleton<ShellModel>();
                        services.AddSingleton<MainModel>();
                        services.AddSingleton<BookmarksModel>();
                    })
                    .UseNavigation(ReactiveViewModelMappings.ViewModelMappings, RegisterRoutes)
                );
            
            System.Diagnostics.Debug.WriteLine("[App] Builder configured");
            
            MainWindow = builder.Window;

#if DEBUG
            MainWindow.UseStudio();
#endif
            MainWindow.SetWindowIcon();

            System.Diagnostics.Debug.WriteLine("[App] About to navigate to Shell");
            Host = await builder.NavigateAsync<Shell>();
            System.Diagnostics.Debug.WriteLine("[App] Navigation completed, Host assigned");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[App] EXCEPTION in OnLaunched: {ex}");
            throw;
        }
    }

    private static void RegisterRoutes(IViewRegistry views, IRouteRegistry routes)
    {
        System.Diagnostics.Debug.WriteLine("[App] RegisterRoutes called");
        
        try
        {
            views.Register(
                new ViewMap<Shell, ShellModel>(),
                new ViewMap<MainPage, MainModel>(),
                new ViewMap<BookmarksPage, BookmarksModel>()
            );
            
            System.Diagnostics.Debug.WriteLine("[App] Views registered");

            routes.Register(
                new RouteMap("", View: views.FindByViewModel<ShellModel>(),
                    Nested:
                    [
                        new RouteMap("Main", View: views.FindByViewModel<MainModel>(), IsDefault: true),
                        new RouteMap("Bookmarks", View: views.FindByViewModel<BookmarksModel>())
                    ]
                )
            );
            
            System.Diagnostics.Debug.WriteLine("[App] Routes registered");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[App] EXCEPTION in RegisterRoutes: {ex}");
            throw;
        }
    }
}