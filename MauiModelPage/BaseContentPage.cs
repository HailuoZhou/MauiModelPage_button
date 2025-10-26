using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiModelPage
{
    public  class BaseContentPage : ContentPage
    {
        protected Button floatingButton;

        public BaseContentPage()
        { 
            // Don't create the button in constructor - do it later
        }

     
        protected override void OnAppearing()
        {
            base.OnAppearing(); // ⭐ Important - call base first

            if (floatingButton == null)
            {
                CreateAndAddFloatingButton();
            }
        }

        private void CreateAndAddFloatingButton()
        {
            floatingButton = new Button
            {
                Text = "?",
                FontSize = 20,
                TextColor = Colors.White,
                BackgroundColor = Color.FromArgb("#6200EE"),
                CornerRadius = 28,
                WidthRequest = 56,
                HeightRequest = 56,
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.End,
                // Margin: left, top, right, bottom (20 from right, 40 above tab bar)
                Margin = new Thickness(16, 16, 20, 40)
            };

            floatingButton.Clicked += OnFabClicked;

            // Add to the page
            AddButtonToPage();
        }

    private Frame? toastFrame;
    private bool isToastVisible = false;
    
        private void AddButtonToPage()
        {
            if (Content is Grid grid)
            {
                grid.Children.Add(floatingButton);
            }
            else if (Content != null)
            {
                // Wrap existing content in Grid
                var existingContent = Content;
                var newGrid = new Grid();
                newGrid.Children.Add(existingContent);
                newGrid.Children.Add(floatingButton);
                Content = newGrid;
            }
        }

        protected virtual async void OnFabClicked(object sender, EventArgs e)
        {
            if (!isToastVisible)
            {
                // Show multi-line toast above the button
                var toastLabel = new Label
                {
                    Text = "Ready to submit your\nchild care expense?\n\nTap here to get started!",
                    BackgroundColor = Colors.Transparent,
                    TextColor = Colors.White,
                    Padding = new Thickness(0),
                    FontSize = 15,
                    HorizontalTextAlignment = TextAlignment.Center,
                    VerticalTextAlignment = TextAlignment.Center,
                    LineBreakMode = LineBreakMode.WordWrap,
                    MaxLines = 3,
                    WidthRequest = 220
                };
                toastFrame = new Frame
                {
                    Content = toastLabel,
                    BackgroundColor = Color.FromArgb("#333333"),
                    CornerRadius = 12,
                    Padding = new Thickness(12, 8),
                    Opacity = 0.97,
                    HasShadow = true,
                    HorizontalOptions = LayoutOptions.End,
                    VerticalOptions = LayoutOptions.End,
                    Margin = new Thickness(0, 0, 8, 110), // just above button
                    MinimumWidthRequest = 220,
                    MaximumWidthRequest = 260
                };
                if (Content is Grid grid)
                {
                    grid.Children.Add(toastFrame);
                }
                isToastVisible = true;
                return;
            }
            // Second tap: remove toast and open modal
            if (toastFrame != null && Content is Grid grid2)
            {
                grid2.Children.Remove(toastFrame);
                toastFrame = null;
            }
            isToastVisible = false;
            // Open modal
            var serviceProvider = MauiModelPage.Services.ServiceHelper.Services;
            var navService = (MauiModelPage.Services.INavigationTrackingService?)serviceProvider.GetService(typeof(MauiModelPage.Services.INavigationTrackingService));
            if (navService == null)
            {
                await DisplayAlert("Error", "NavigationTrackingService not found.", "OK");
                return;
            }
            var viewModel = new MauiModelPage.ViewModels.HelpPageViewModel(navService);
            var modalPage = new MauiModelPage.Views.HelpPage(viewModel);
            await Navigation.PushModalAsync((Page)modalPage);
        }
    }
}
