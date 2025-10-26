using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiModelPage.Services;

namespace MauiModelPage.ViewModels;

public partial class ProfilePageViewModel : BaseViewModel
{
    private readonly INavigationTrackingService _navigationTrackingService;

    [ObservableProperty]
    public partial string UserName { get; set; }

    [ObservableProperty]
    public partial string UserEmail { get; set; }

    [ObservableProperty]
    public partial string PhoneNumber { get; set; }

    [ObservableProperty]
    public partial string Address { get; set; }

    [ObservableProperty]
    public partial string MemberSince { get; set; }

    public ProfilePageViewModel(INavigationTrackingService navigationTrackingService)
    {
        Title = "User Profile";
        _navigationTrackingService = navigationTrackingService;
        
        // Initialize with sample data
        UserName = "John Doe";
        UserEmail = "john.doe@email.com";
        PhoneNumber = "+1 (555) 123-4567";
        Address = "123 Main Street, Anytown, USA";
        MemberSince = "Member since January 2020";
    }

    [RelayCommand]
    private async Task EditProfile()
    {
        // TODO: Navigate to edit profile page or show edit modal
        await Shell.Current.DisplayAlert("Edit Profile", "Edit profile functionality coming soon!", "OK");
    }

    [RelayCommand]
    private async Task ChangePassword()
    {
        // TODO: Navigate to change password page
        await Shell.Current.DisplayAlert("Change Password", "Change password functionality coming soon!", "OK");
    }

    [RelayCommand]
    private async Task Notifications()
    {
        // TODO: Navigate to notifications settings
        await Shell.Current.DisplayAlert("Notifications", "Notification settings coming soon!", "OK");
    }

    [RelayCommand]
    private async Task BackToActivity()
    {
        await Shell.Current.GoToAsync("//ActivityPage");
    }
}
