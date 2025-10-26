using MauiModelPage.ViewModels;

namespace MauiModelPage.Views;

public partial class QuickStartPage : ContentPage
{
    public QuickStartPage(QuickStartPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
