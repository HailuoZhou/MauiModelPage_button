using MauiModelPage.Views;

namespace MauiModelPage.Services;

public interface INavigationTrackingService
{
    string? PreviousTab { get; set; }
    string? PreviousPage { get; set; }
    bool IsModalContext { get; set; }
    Func<Task>? ShowHelpModalDelegate { get; set; }
    Action? RestorePreviousTabSelectionDelegate { get; set; }
    void SetPreviousTab(string tabRoute);
    void SetPreviousPage(string pageRoute);
    void SetModalContext(bool isModal);
    string GetPreviousTabOrDefault();
    string GetPreviousPageOrTab();
    Task<bool> NavigateBack();
    void RestorePreviousTabSelection();
}

public class NavigationTrackingService : INavigationTrackingService
{
    public string? PreviousTab { get; set; }
    public string? PreviousPage { get; set; }
    public bool IsModalContext { get; set; }
    public Func<Task>? ShowHelpModalDelegate { get; set; }
    public Action? RestorePreviousTabSelectionDelegate { get; set; }

    public void SetPreviousTab(string tabRoute)
    {
        PreviousTab = tabRoute;
        // Don't clear PreviousPage when switching tabs - we want to remember specific pages
    }

    public void SetPreviousPage(string pageRoute)
    {
        PreviousPage = pageRoute;
    }

    public void SetModalContext(bool isModal)
    {
        IsModalContext = isModal;
    }

    public string GetPreviousTabOrDefault()
    {
        return PreviousTab ?? "//MainPage";
    }

    public string GetPreviousPageOrTab()
    {
        // If we have a specific page to return to, prioritize that
        // Otherwise fall back to the previous tab
        return PreviousPage ?? GetPreviousTabOrDefault();
    }

    public async Task<bool> NavigateBack()
    {
        if (IsModalContext)
        {
            // First navigate back to the previous tab/page to restore the underlying view
            var previousLocation = GetPreviousPageOrTab();
            await Shell.Current.GoToAsync(previousLocation);
            
            // Then show the help modal using the delegate (which ensures proper tab selection)
            if (ShowHelpModalDelegate != null)
            {
                await ShowHelpModalDelegate();
                return true;
            }
            
            // Fallback to direct modal creation if delegate is not set
            var helpViewModel = ServiceHelper.Services.GetService<ViewModels.HelpPageViewModel>();
            if (helpViewModel != null)
            {
                var helpModal = new Views.HelpPage(helpViewModel);
                await Shell.Current.Navigation.PushModalAsync(helpModal, true);
                return true;
            }
        }
        
        // Default navigation behavior
        var target = GetPreviousPageOrTab();
        await Shell.Current.GoToAsync(target);
        return true;
    }

    public void RestorePreviousTabSelection()
    {
        // Call the delegate to restore the previous tab selection
        RestorePreviousTabSelectionDelegate?.Invoke();
    }
}
