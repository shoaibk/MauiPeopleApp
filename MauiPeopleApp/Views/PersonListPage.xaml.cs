using MauiPeopleApp.Models;
using MauiPeopleApp.ViewModels;
using MauiPeopleApp.Services;

namespace MauiPeopleApp.Views;

public partial class PersonListPage : ContentPage
{
    private readonly IBiometricService _biometrics;
    private PersonListViewModel ViewModel => (PersonListViewModel)BindingContext;

    public PersonListPage(PersonListViewModel vm, IBiometricService biometrics)
    {
        InitializeComponent();
        BindingContext = vm;
        _biometrics = biometrics;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var ok = await _biometrics.AuthenticateAsync("Authenticate to view the people list");
        if (!ok)
        {
            await DisplayAlert("Authentication failed", "Unable to verify your identity.", "OK");
            await Navigation.PopAsync();
            return;
        }

        if (ViewModel.People.Count == 0)
            await ViewModel.LoadPeopleAsync();
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection?.FirstOrDefault() is not Person selected) return;
        ((CollectionView)sender).SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(PersonDetailPage),
            new Dictionary<string, object> { ["Person"] = selected });
    }
}