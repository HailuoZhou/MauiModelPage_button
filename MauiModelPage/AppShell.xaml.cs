using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using MauiModelPage.Services;
using MauiModelPage.Views;
using System.Linq;

namespace MauiModelPage
{
    public partial class AppShell : Shell
    {
        private readonly INavigationTrackingService? _navigationTrackingService;
        private bool _isHelpTabVisuallySelected = false;

        public AppShell()
        {
            InitializeComponent();

            // Register modal and navigation routes
            Routing.RegisterRoute("QuickStartPage", typeof(QuickStartPage));
            Routing.RegisterRoute("DocumentationPage", typeof(DocumentationPage));
            Routing.RegisterRoute("ProfilePage", typeof(ProfilePage));
            Routing.RegisterRoute("BenefitsCardPage", typeof(BenefitsCardPage));
            Routing.RegisterRoute("NewHelpPage", typeof(NewHelpPage));

            // Get the navigation tracking service from DI
            // _navigationTrackingService = ServiceHelper.Services.GetService<INavigationTrackingService>();

            //// Set the delegate so the service can call our ShowHelpModal method
            //if (_navigationTrackingService != null)
            //{
            //    _navigationTrackingService.ShowHelpModalDelegate = ShowHelpModal;
            //    _navigationTrackingService.RestorePreviousTabSelectionDelegate = RestorePreviousTabSelection;
            //}

            // Subscribe to navigation events
            //this.Navigated += OnShellNavigated;
            //this.Navigating += OnShellNavigating;
        }

        //private async void OnGlobalFabClicked(object sender, EventArgs e)
        //{
        //    // Handle the FAB click - this will be the same across all tabs
        //    // You can navigate, show a popup, etc.
        //    await DisplayAlert("FAB", "Floating button clicked!", "OK");

        //    // Or navigate to a specific page
        //    // await Shell.Current.GoToAsync("//SomePage");
        //}

        //private async void OnShellNavigating(object? sender, ShellNavigatingEventArgs e)
        //{
        //    //// Check if navigating to Help page
        //    if (e.Target.Location.OriginalString.Contains("NewHelpPage") ||
        //        e.Target.Location.OriginalString.Contains("///NewHelpPage"))
        //    {
        //        // Cancel the navigation to prevent NewHelpPage from loading
        //        e.Cancel();

        //        //// Use dispatcher to show modal immediately while keeping current page
        //        //Microsoft.Maui.Controls.Application.Current?.Dispatcher.Dispatch(async () =>
        //        //{
        //        //    await Task.Delay(50);

        //        //    // Set modal context
        //        //    _navigationTrackingService?.SetModalContext(true);

        //        //    // Show modal over the current page (not NewHelpPage)
        //        //    await ShowHelpModal();
        //        //});


        //        _navigationTrackingService?.SetModalContext(true);

        //        // Show modal over the current page (not NewHelpPage)
        //        await ShowHelpModal();
        //    }
        //}

        //private async Task ShowHelpModal()
        //{
        //    try
        //    {
        //        var helpViewModel = ServiceHelper.Services.GetService<ViewModels.HelpPageViewModel>();
        //        if (helpViewModel != null)
        //        {
        //            var helpModal = new HelpPage(helpViewModel);
        //            await Shell.Current.Navigation.PushModalAsync(helpModal, true); // true for slide-up animation
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        await Shell.Current.DisplayAlert("Error", "Could not display help", "OK");
        //    }
        //}

         
        //private void OnShellNavigated(object? sender, ShellNavigatedEventArgs e)
        //{
        //    // Track the current route when navigating - we need this to know what tab to overlay
        //    var currentRoute = e.Current.Location.ToString();
            
        //    if (currentRoute.Contains("MainPage"))
        //    {
        //        _navigationTrackingService?.SetPreviousTab("//MainPage");
        //    }
        //    else if (currentRoute.Contains("ActivityPage"))
        //    {
        //        _navigationTrackingService?.SetPreviousTab("//ActivityPage");
        //    }
        //    else if (currentRoute.Contains("ProfilePage"))
        //    {
        //        // User is on Profile page - remember this specific location
        //        _navigationTrackingService?.SetPreviousPage("//ProfilePage");
        //    }
        //    else if (currentRoute.Contains("BenefitsCardPage"))
        //    {
        //        // User is on Benefits Card page - remember this specific location
        //        _navigationTrackingService?.SetPreviousPage("//BenefitsCardPage");
        //    }
        //    else if (currentRoute.Contains("QuickStartPage"))
        //    {
        //        // User is on Quick Start page - remember this specific location
        //        _navigationTrackingService?.SetPreviousPage("//QuickStartPage");
        //    }
        //    else if (currentRoute.Contains("DocumentationPage"))
        //    {
        //        // User is on Documentation page - remember this specific location
        //        _navigationTrackingService?.SetPreviousPage("//DocumentationPage");
        //    }
        //}


        //private async Task SetHelpTabAsSelected()
        //{
        //    try
        //    {
        //        // Find the Help tab and set it as selected
        //        var tabBar = this.Items.OfType<TabBar>().FirstOrDefault();
        //        if (tabBar != null)
        //        {
        //            var helpTab = tabBar.Items.FirstOrDefault(item =>
        //                item.Route == "NewHelpPage" || item.Title == "Help");

        //            if (helpTab != null)
        //            {
        //                // Set the help tab as current to show visual selection
        //                tabBar.CurrentItem = helpTab;

        //                // Small delay to ensure visual update
        //                await Task.Delay(50);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        // If manual selection fails, continue anyway
        //    }
        //}

        //private void RestorePreviousTabSelection()
        //{
        //    try
        //    {
        //        var tabBar = this.Items.OfType<TabBar>().FirstOrDefault();
        //        if (tabBar != null && _navigationTrackingService != null)
        //        {
        //            var previousTab = _navigationTrackingService.GetPreviousTabOrDefault();
                    
        //            // Find the tab based on the previous route
        //            ShellSection? targetTab = null;
        //            if (previousTab.Contains("MainPage"))
        //            {
        //                targetTab = tabBar.Items.FirstOrDefault(item => item.Route == "MainPage" || item.Title == "Home");
        //            }
        //            else if (previousTab.Contains("ActivityPage"))
        //            {
        //                targetTab = tabBar.Items.FirstOrDefault(item => item.Route == "ActivityPage" || item.Title == "Activity");
        //            }

        //            if (targetTab != null)
        //            {
        //                tabBar.CurrentItem = targetTab;
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        // If restoring selection fails, continue anyway
        //    }
        //}
    }
}
