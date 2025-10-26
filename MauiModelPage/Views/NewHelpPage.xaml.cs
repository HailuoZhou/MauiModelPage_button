using MauiModelPage.ViewModels;

namespace MauiModelPage.Views
{
    public partial class NewHelpPage : ContentPage
    {
        public NewHelpPage(NewHelpPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
