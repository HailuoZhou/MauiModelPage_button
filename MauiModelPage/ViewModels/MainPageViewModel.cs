using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiModelPage.Services;

namespace MauiModelPage.ViewModels;

public partial class MainPageViewModel : BaseViewModel
{
    private int _count = 0;
    private readonly INavigationTrackingService _navigationTrackingService;

    [ObservableProperty]
    public partial string CounterText { get; set; }

    public MainPageViewModel(INavigationTrackingService navigationTrackingService)
    {
        Title = "Home";
        CounterText = "Click me";
        _navigationTrackingService = navigationTrackingService;
        
        // Set this as the previous tab when this page is loaded
        _navigationTrackingService.SetPreviousTab("//MainPage");
    }

    [RelayCommand]
    private void Counter()
    {
        _count++;

        if (_count == 1)
            CounterText = $"Clicked {_count} time";
        else
            CounterText = $"Clicked {_count} times";
    }
}
