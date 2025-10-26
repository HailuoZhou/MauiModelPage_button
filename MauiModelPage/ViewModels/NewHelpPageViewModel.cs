using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiModelPage.Services;
using MauiModelPage.Views;

namespace MauiModelPage.ViewModels
{
    public partial class NewHelpPageViewModel : BaseViewModel
    {
        private readonly INavigationTrackingService _navigationTrackingService;

        public NewHelpPageViewModel(INavigationTrackingService navigationTrackingService)
        {
            _navigationTrackingService = navigationTrackingService;
            Title = "Help";
        }

        //[RelayCommand]
        //private async Task ShowPopup()
        //{
        //    try
        //    {
        //        // Get the NewHelpPopupPageViewModel from DI
        //        var popupViewModel = ServiceHelper.Services.GetService<NewHelpPopupPageViewModel>();
                
        //        if (popupViewModel != null)
        //        {
        //            // Create the Help popup
        //            var helpPopup = new NewHelpPopupPage(popupViewModel);
                    
        //            // Try to show the popup (this will be implemented once we figure out the correct API)
        //            // For now, just show a message
        //            await Shell.Current.DisplayAlert("Info", "Popup created successfully. Popup API integration pending.", "OK");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        await Shell.Current.DisplayAlert("Error", $"Failed to show popup: {ex.Message}", "OK");
        //    }
        //}
    }
}
