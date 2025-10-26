using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.Input;
using MauiModelPage.Services;

namespace MauiModelPage.ViewModels;

public partial class HelpPageViewModel : BaseViewModel
{
    private readonly INavigationTrackingService _navigationTrackingService;

    public HelpPageViewModel(INavigationTrackingService navigationTrackingService)
    {
        Title = "Help Page";
        _navigationTrackingService = navigationTrackingService;
    }

    [RelayCommand]
    private async Task Close()
    {
        // Reset modal context when closing modal
        _navigationTrackingService.SetModalContext(false);
        
        // For modal, close the modal page instead of navigating
        await Shell.Current.Navigation.PopModalAsync();
    }

    [RelayCommand]
    private async Task QuickStart()
    {
        // Keep modal context and navigate to QuickStart page
        await Shell.Current.GoToAsync("QuickStartPage");
    }

    [RelayCommand]
    private async Task Documentation()
    {
        // Keep modal context and navigate to Documentation page
        await Shell.Current.GoToAsync("DocumentationPage");
    }
}
