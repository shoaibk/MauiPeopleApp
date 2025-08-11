using Plugin.Fingerprint;
using Plugin.Fingerprint.Abstractions;

namespace MauiPeopleApp.Services;

public interface IBiometricService
{
    Task<bool> AuthenticateAsync(string reason = "Please authenticate to continue");
}

public class BiometricService : IBiometricService
{
    private static bool _alreadyChecked;

    public async Task<bool> AuthenticateAsync(string reason = "Please authenticate to continue")
    {
        if (_alreadyChecked) return true;

        try
        {
            var availability = await CrossFingerprint.Current.GetAvailabilityAsync();
            if (availability != FingerprintAvailability.Available)
            {
                _alreadyChecked = true; 
                return true;
            }

            var cfg = new AuthenticationRequestConfiguration("Authentication required", reason)
            {
                AllowAlternativeAuthentication = true
            };

            var result = await CrossFingerprint.Current.AuthenticateAsync(cfg);
            _alreadyChecked = result.Authenticated;
            return result.Authenticated;
        }
        catch
        {
            _alreadyChecked = true; 
            return true;
        }
    }
}