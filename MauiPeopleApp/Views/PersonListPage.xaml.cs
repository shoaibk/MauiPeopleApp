using MauiPeopleApp.Models;
using MauiPeopleApp.ViewModels;
using MauiPeopleApp.Services;

namespace MauiPeopleApp.Views;

public partial class PersonListPage : ContentPage
{
    private PersonListViewModel? ViewModel => BindingContext as PersonListViewModel;

    public PersonListPage(PersonService personService)
    {
        InitializeComponent();
        BindingContext = new PersonListViewModel(personService);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (ViewModel?.People.Count == 0)
            ViewModel.LoadPeopleCommand.Execute(null);
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Person selectedPerson)
        {
            // Navigate to detail page
            await Shell.Current.GoToAsync("PersonDetail");
        }
    }
}