using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml.Data;

namespace newsapp.Presentation;

[Bindable]
public partial class ShellModel : ObservableObject
{
    [ObservableProperty]
    private bool isMainPageActive = true;

    [ObservableProperty]
    private bool isBookmarksPageActive = false;

    public void SetActivePage(string pageName)
    {
        IsMainPageActive = pageName == "Main";
        IsBookmarksPageActive = pageName == "Bookmarks";
    }
}