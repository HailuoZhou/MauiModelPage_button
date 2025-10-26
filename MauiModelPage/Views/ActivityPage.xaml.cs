using MauiModelPage.ViewModels;

namespace MauiModelPage.Views
{
    public partial class ActivityPage : MauiModelPage.BaseContentPage
    {
        public ActivityPage(ActivityPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
