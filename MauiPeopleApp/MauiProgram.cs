using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using MauiPeopleApp.Services;
using MauiPeopleApp.ViewModels;
using MauiPeopleApp.Views;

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

        builder.Services.AddHttpClient();

  
        builder.Services.AddSingleton<PersonService>();
        builder.Services.AddSingleton<IBiometricService, BiometricService>();
        builder.Services.AddSingleton<PersonListViewModel>();
        builder.Services.AddTransient<PersonListPage>();
        builder.Services.AddTransient<PersonDetailPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}