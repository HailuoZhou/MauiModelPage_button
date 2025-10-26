using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiModelPage.Models;
using MauiModelPage.Services;
using System.Collections.ObjectModel;

namespace MauiModelPage.ViewModels;

public partial class BenefitsCardPageViewModel : BaseViewModel
{
    private readonly INavigationTrackingService _navigationTrackingService;

    [ObservableProperty]
    public partial string CardNumber { get; set; }

    [ObservableProperty]
    public partial string MemberSince { get; set; }

    [ObservableProperty]
    public partial string MembershipTier { get; set; }

    [ObservableProperty]
    public partial string Points { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<Benefit> Benefits { get; set; }

    public BenefitsCardPageViewModel(INavigationTrackingService navigationTrackingService)
    {
        Title = "Benefits Card";
        _navigationTrackingService = navigationTrackingService;
        
        // Initialize with sample data
        CardNumber = "•••• •••• •••• 1234";
        MemberSince = "01/20";
        MembershipTier = "GOLD";
        Points = "2,450";
        
        Benefits = new ObservableCollection<Benefit>
        {
            new Benefit
            {
                Icon = "🏪",
                Title = "Store Discount",
                Description = "Get 15% off all purchases",
                Value = "15%"
            },
            new Benefit
            {
                Icon = "🚚",
                Title = "Free Shipping",
                Description = "Free shipping on orders over $50",
                Value = "FREE"
            },
            new Benefit
            {
                Icon = "🎂",
                Title = "Birthday Bonus",
                Description = "Special birthday month rewards",
                Value = "500 pts"
            },
            new Benefit
            {
                Icon = "⭐",
                Title = "Bonus Points",
                Description = "Earn 2x points on weekends",
                Value = "2x"
            },
            new Benefit
            {
                Icon = "🎯",
                Title = "Early Access",
                Description = "Exclusive access to sales",
                Value = "VIP"
            }
        };
    }

    [RelayCommand]
    private async Task RedeemPoints()
    {
        await Shell.Current.DisplayAlert("Redeem Points", "Points redemption coming soon! You have " + Points + " points available.", "OK");
    }

    [RelayCommand]
    private async Task ViewHistory()
    {
        await Shell.Current.DisplayAlert("Transaction History", "View your benefits usage history coming soon!", "OK");
    }

    [RelayCommand]
    private async Task ShareCard()
    {
        await Shell.Current.DisplayAlert("Share Card", "Share your benefits card with friends coming soon!", "OK");
    }

    [RelayCommand]
    private async Task BackToActivity()
    {
        await Shell.Current.GoToAsync("//ActivityPage");
    }
}
