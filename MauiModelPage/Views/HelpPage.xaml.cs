using MauiModelPage.ViewModels;

namespace MauiModelPage.Views
{
    public partial class HelpPage : Microsoft.Maui.Controls.ContentPage
    {
        public HelpPage(HelpPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        
        }
    }
}
