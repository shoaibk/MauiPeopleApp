using Plugin.Fingerprint;
using Plugin.Fingerprint.Abstractions;

namespace MauiPeopleApp.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnClicked(object sender, EventArgs e)
    {
        try
        {
            var isAvailable = await CrossFingerprint.Current.IsAvailableAsync(allowAlternativeAuthentication:true);

            if (!isAvailable)
            {
                await Shell.Current.DisplayAlert("Error", "Biometric authentication not available.", "OK");
                return;
            }

            var result = await CrossFingerprint.Current.AuthenticateAsync(new AuthenticationRequestConfiguration("Authentication", "Authenticate to continue")
            {
                CancelTitle = "Cancel",
                FallbackTitle = "Use PIN"
            });

            if (result.Authenticated)
            {
                await Shell.Current.GoToAsync("//People");
            }
            else
            {
                await Shell.Current.DisplayAlert("Failed", "Authentication failed.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Authentication error: {ex.Message}", "OK");
            await Shell.Current.GoToAsync("//People");
        }
    }
}