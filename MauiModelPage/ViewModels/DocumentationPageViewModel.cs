using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiModelPage.Services;
using System.Collections.ObjectModel;

namespace MauiModelPage.ViewModels;

public partial class DocumentationPageViewModel : BaseViewModel
{
    private readonly INavigationTrackingService _navigationTrackingService;

    [ObservableProperty]
    public partial ObservableCollection<string> TechnicalFeatures { get; set; }

    public DocumentationPageViewModel(INavigationTrackingService navigationTrackingService)
    {
        Title = "Documentation";
        _navigationTrackingService = navigationTrackingService;
        
        TechnicalFeatures = new ObservableCollection<string>
        {
            ".NET MAUI 9.0 with latest C# language features",
            "CommunityToolkit.Maui for enhanced UI controls",
            "CommunityToolkit.Mvvm for modern MVVM implementation",
            "Partial properties with ObservableProperty attributes",
            "Shell navigation with tab-based routing system",
            "Custom modal overlay design with precise dimming control",
            "Dependency injection with singleton service registration",
            "Navigation tracking service for intelligent tab return behavior",
            "Cross-platform consistent UI design and behavior",
            "Accessibility support with semantic properties throughout"
        };
    }

    [RelayCommand]
    private async Task GoToQuickStart()
    {
        await Shell.Current.GoToAsync("QuickStartPage");
    }

    [RelayCommand]
    private async Task GoToHelp()
    {
        await Shell.Current.GoToAsync("//HelpPage");
    }

    [RelayCommand]
    private async Task NavigateBack()
    {
        // Use the enhanced navigation tracking service to handle back navigation
        await _navigationTrackingService.NavigateBack();
    }
}
