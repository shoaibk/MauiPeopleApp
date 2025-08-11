using Plugin.Fingerprint;
using Plugin.Fingerprint.Abstractions;

namespace MauiPeopleApp.Services;

public class BiometricService
{
    public async Task<bool> AuthenticateAsync(string reason = "Please authenticate to access the app")
    {
        var availability = await CrossFingerprint.Current.IsAvailableAsync();
        
        if (!availability)
        {
            // Fallback to no authentication if biometrics are not available
            return true;
        }

        var request = new AuthenticationRequestConfiguration(reason, "Biometric Authentication")
        {
            FallbackTitle = "Use PIN",
            AllowAlternativeAuthentication = true
        };

        var result = await CrossFingerprint.Current.AuthenticateAsync(request);
        return result.Authenticated;
    }

    public async Task<bool> IsAvailableAsync()
    {
        return await CrossFingerprint.Current.IsAvailableAsync();
    }
}
