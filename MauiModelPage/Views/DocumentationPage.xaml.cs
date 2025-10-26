using MauiModelPage.ViewModels;

namespace MauiModelPage.Views;

public partial class DocumentationPage : ContentPage
{
    public DocumentationPage(DocumentationPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
