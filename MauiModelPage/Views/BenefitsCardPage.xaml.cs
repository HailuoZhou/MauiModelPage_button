using MauiModelPage.ViewModels;

namespace MauiModelPage.Views;

public partial class BenefitsCardPage : MauiModelPage.BaseContentPage
{
    public BenefitsCardPage(BenefitsCardPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
