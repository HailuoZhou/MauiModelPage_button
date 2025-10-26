using MauiModelPage.ViewModels;

namespace MauiModelPage.Views;

public partial class ProfilePage : MauiModelPage.BaseContentPage
{
    public ProfilePage(ProfilePageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
