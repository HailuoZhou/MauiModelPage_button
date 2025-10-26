using MauiModelPage.ViewModels;

namespace MauiModelPage.Views
{
    public partial class MainPage : MauiModelPage.BaseContentPage
    {
        public MainPage(MainPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
