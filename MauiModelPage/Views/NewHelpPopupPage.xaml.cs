using CommunityToolkit.Maui.Views;
using MauiModelPage.ViewModels;

namespace MauiModelPage.Views
{
    public partial class NewHelpPopupPage : Popup
    {
        public NewHelpPopupPage(NewHelpPopupPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            
            // Set the popup reference in the view model
            viewModel.SetPopup(this);
        }
    }
}
