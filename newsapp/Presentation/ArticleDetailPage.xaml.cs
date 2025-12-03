using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using newsapp.Models;

namespace newsapp.Presentation;

public sealed partial class ArticleDetailPage : Page
{
    private Article? _pendingArticle;

    public ArticleDetailPage()
    {
        this.InitializeComponent();
        this.Loaded += ArticleDetailPage_Loaded;
    }

    private void ArticleDetailPage_Loaded(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine($"[ArticleDetailPage] Loaded event fired");
        
        // If DataContext is not set, resolve from services
        if (this.DataContext == null || this.DataContext is not ArticleDetailModel)
        {
            System.Diagnostics.Debug.WriteLine("[ArticleDetailPage] DataContext not set, resolving from services");
            if (Application.Current is App app && app.Host != null)
            {
                var detailModel = app.Host.Services.GetService<ArticleDetailModel>();
                if (detailModel != null)
                {
                    this.DataContext = detailModel;
                    System.Diagnostics.Debug.WriteLine("[ArticleDetailPage] Set ArticleDetailModel as DataContext");
                    
                    // If there's a pending article, set it now
                    if (_pendingArticle != null && this.DataContext is ArticleDetailModel model)
                    {
                        model.Article = _pendingArticle;
                        System.Diagnostics.Debug.WriteLine($"[ArticleDetailPage] Set pending article in model: {_pendingArticle.Title}");
                        System.Diagnostics.Debug.WriteLine($"[ArticleDetailPage] Model.Article is now: {model.Article.Title}");
                        _pendingArticle = null;
                    }
                }
            }
        }
        else if (this.DataContext is ArticleDetailModel model && _pendingArticle != null)
        {
            model.Article = _pendingArticle;
            System.Diagnostics.Debug.WriteLine($"[ArticleDetailPage] Set pending article in already-set model: {_pendingArticle.Title}");
            _pendingArticle = null;
        }

        // Start entrance animation
        DetailEntranceStoryboard?.Begin();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        System.Diagnostics.Debug.WriteLine($"[ArticleDetailPage] OnNavigatedTo called");

        // Get the article from navigation parameter
        if (e.Parameter is Article article)
        {
            System.Diagnostics.Debug.WriteLine($"[ArticleDetailPage] Received article: {article.Title}");
            
            if (this.DataContext is ArticleDetailModel model)
            {
                model.Article = article;
                System.Diagnostics.Debug.WriteLine($"[ArticleDetailPage] Set article in model immediately");
            }
            else
            {
                // Store for later if DataContext isn't ready yet
                _pendingArticle = article;
                System.Diagnostics.Debug.WriteLine($"[ArticleDetailPage] Storing article to set after DataContext is ready");
            }
        }
        else
        {
            System.Diagnostics.Debug.WriteLine($"[ArticleDetailPage] ERROR: No article in navigation parameter");
        }
    }
}
