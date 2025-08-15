using MauiPeopleApp.Services;
using MauiPeopleApp.ViewModels;
using MauiPeopleApp.Views;
using Microsoft.Extensions.Logging;
using Plugin.Fingerprint;
using Plugin.Fingerprint.Abstractions;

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

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton(sp =>
        {
            var client = new HttpClient { BaseAddress = new Uri("https://reqres.in/api/") };
            client.DefaultRequestHeaders.Add("x-api-key", "reqres-free-v1");
            return client;
        });
        builder.Services.AddSingleton<PersonService>();

        builder.Services.AddSingleton<PersonListViewModel>();
        builder.Services.AddTransient<PersonDetailViewModel>();

        builder.Services.AddSingleton<PersonListPage>();
        builder.Services.AddTransient<PersonDetailPage>();

        builder.Services.AddSingleton(typeof(IFingerprint), CrossFingerprint.Current);

        return builder.Build();
    }
}