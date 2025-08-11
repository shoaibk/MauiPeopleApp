using Microsoft.Extensions.Logging;
using MauiPeopleApp.Services;
using MauiPeopleApp.Views;
using MauiPeopleApp.ViewModels;

namespace MauiPeopleApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Register services
        builder.Services.AddSingleton<PersonService>();
        builder.Services.AddSingleton<BiometricService>();

        // Register ViewModels
        builder.Services.AddTransient<PersonListViewModel>();
        builder.Services.AddTransient<PersonDetailViewModel>();
        builder.Services.AddTransient<LoginViewModel>();

        // Register Views
        builder.Services.AddTransient<PersonListPage>();
        builder.Services.AddTransient<PersonDetailPage>();
        builder.Services.AddTransient<LoginPage>();

        // Register Shell and App
        builder.Services.AddTransient<AppShell>();
        builder.Services.AddTransient<App>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}