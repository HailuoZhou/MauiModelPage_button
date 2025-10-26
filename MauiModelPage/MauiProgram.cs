using Microsoft.Extensions.Logging;
using MauiModelPage.Views;
using MauiModelPage.ViewModels;
using MauiModelPage.Services;
using CommunityToolkit.Maui;

namespace MauiModelPage
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Register Services
            builder.Services.AddSingleton<INavigationTrackingService, NavigationTrackingService>();

            // Register ViewModels
            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddSingleton<ActivityPageViewModel>();
            builder.Services.AddTransient<HelpPageViewModel>();
            builder.Services.AddTransient<NewHelpPageViewModel>();
            builder.Services.AddTransient<NewHelpPopupPageViewModel>();
            builder.Services.AddTransient<QuickStartPageViewModel>();
            builder.Services.AddTransient<DocumentationPageViewModel>();
            builder.Services.AddTransient<ProfilePageViewModel>();
            builder.Services.AddTransient<BenefitsCardPageViewModel>();

            // Register Views
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<ActivityPage>();
            builder.Services.AddTransient<HelpPage>();
            builder.Services.AddTransient<NewHelpPage>();
            builder.Services.AddTransient<NewHelpPopupPage>();
            builder.Services.AddTransient<QuickStartPage>();
            builder.Services.AddTransient<DocumentationPage>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<BenefitsCardPage>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            var app = builder.Build();
            
            // Set the service provider for static access
            ServiceHelper.Services = app.Services;
            
            return app;
        }
    }
}
