using System.Windows.Input;
using MauiPeopleApp.Services;

namespace MauiPeopleApp.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly BiometricService _biometricService;
    private string _statusMessage = "Ready to authenticate";
    private Color _statusColor = Colors.Gray;

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public Color StatusColor
    {
        get => _statusColor;
        set => SetProperty(ref _statusColor, value);
    }

    public ICommand AuthenticateCommand { get; }

    public LoginViewModel(BiometricService biometricService)
    {
        _biometricService = biometricService;
        AuthenticateCommand = new Command(async () => await AuthenticateAsync());
    }

    private async Task AuthenticateAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            StatusMessage = "Authenticating...";
            StatusColor = Colors.Blue;

            var isAuthenticated = await _biometricService.AuthenticateAsync();
            
            if (isAuthenticated)
            {
                StatusMessage = "Authentication successful!";
                StatusColor = Colors.Green;
                
                // Navigate to main app after successful authentication
                await Task.Delay(1000); // Show success message briefly
                await Shell.Current.GoToAsync("//People");
            }
            else
            {
                StatusMessage = "Authentication failed. Please try again.";
                StatusColor = Colors.Red;
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
            StatusColor = Colors.Red;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
