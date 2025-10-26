using CommunityToolkit.Mvvm.Input;
using MauiModelPage.Services;

namespace MauiModelPage.ViewModels;

public partial class QuickStartPageViewModel : BaseViewModel
{
    private readonly INavigationTrackingService _navigationTrackingService;

    public QuickStartPageViewModel(INavigationTrackingService navigationTrackingService)
    {
        Title = "Quick Start";
        _navigationTrackingService = navigationTrackingService;
    }

    [RelayCommand]
    private async Task GoToHome()
    {
        await Shell.Current.GoToAsync("//MainPage");
    }

    [RelayCommand]
    private async Task GoToActivity()
    {
        await Shell.Current.GoToAsync("//ActivityPage");
    }

    [RelayCommand]
    private async Task GoToDocumentation()
    {
        await Shell.Current.GoToAsync("DocumentationPage");
    }

    [RelayCommand]
    private async Task GoToHelp()
    {
        await Shell.Current.GoToAsync("//HelpPage");
    }

    [RelayCommand]
    private async Task NavigateBack()
    {
        // Use the enhanced navigation tracking service to handle back navigation
        await _navigationTrackingService.NavigateBack();
    }
}
