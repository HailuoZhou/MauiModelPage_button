using CommunityToolkit.Mvvm.Input;
using MauiModelPage.Services;

namespace MauiModelPage.ViewModels;

public partial class ActivityPageViewModel : BaseViewModel
{
    private readonly INavigationTrackingService _navigationTrackingService;

    public ActivityPageViewModel(INavigationTrackingService navigationTrackingService)
    {
        Title = "Activity Page";
        _navigationTrackingService = navigationTrackingService;
        
        // Set this as the previous tab when this page is loaded
        _navigationTrackingService.SetPreviousTab("//ActivityPage");
    }

    [RelayCommand]
    private async Task Profile()
    {
        await Shell.Current.GoToAsync("ProfilePage");
    }

    [RelayCommand]
    private async Task BenefitsCard()
    {
        await Shell.Current.GoToAsync("BenefitsCardPage");
    }
}
