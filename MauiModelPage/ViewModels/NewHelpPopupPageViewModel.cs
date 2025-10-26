using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiModelPage.Services;

namespace MauiModelPage.ViewModels
{
    public partial class NewHelpPopupPageViewModel : BaseViewModel
    {
        private readonly INavigationTrackingService _navigationTrackingService;
        private Popup? _popup;

        public NewHelpPopupPageViewModel(INavigationTrackingService navigationTrackingService)
        {
            _navigationTrackingService = navigationTrackingService;
            Title = "Help";
        }

        public void SetPopup(Popup popup)
        {
            _popup = popup;
        }

        [RelayCommand]
        private async Task Close()
        {
            try
            {
                if (_popup != null)
                {
                    await _popup.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to close popup: {ex.Message}", "OK");
            }
        }

        [RelayCommand]
        private async Task QuickStart()
        {
            try
            {
                // Close popup first if it exists
                if (_popup != null)
                {
                    await _popup.CloseAsync();
                }

                // Navigate to Quick Start page
                await Shell.Current.GoToAsync("//QuickStartPage");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to navigate: {ex.Message}", "OK");
            }
        }

        [RelayCommand]
        private async Task Documentation()
        {
            try
            {
                // Close popup first if it exists
                if (_popup != null)
                {
                    await _popup.CloseAsync();
                }

                // Navigate to Documentation page
                await Shell.Current.GoToAsync("//DocumentationPage");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to navigate: {ex.Message}", "OK");
            }
        }
    }
}
