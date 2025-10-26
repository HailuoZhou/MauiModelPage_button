using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiModelPage.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string Title { get; set; }
    
    public BaseViewModel()
    {
        Title = string.Empty;
    }
}
