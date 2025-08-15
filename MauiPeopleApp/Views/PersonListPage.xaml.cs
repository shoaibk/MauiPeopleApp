using MauiPeopleApp.Models;
using MauiPeopleApp.ViewModels;

namespace MauiPeopleApp.Views;

public partial class PersonListPage : ContentPage
{
    public PersonListPage(PersonListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await ((PersonListViewModel)BindingContext).InitializeAsync();
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Person person)
            return;

        await Shell.Current.GoToAsync(nameof(PersonDetailPage), true, new Dictionary<string, object>
        {
            { "Person", person }
        });

        ((CollectionView)sender).SelectedItem = null;
    }
}