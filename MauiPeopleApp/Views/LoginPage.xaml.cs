using MauiPeopleApp.ViewModels;
using MauiPeopleApp.Services;

namespace MauiPeopleApp.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(BiometricService biometricService)
    {
        InitializeComponent();
        BindingContext = new LoginViewModel(biometricService);
    }
}
