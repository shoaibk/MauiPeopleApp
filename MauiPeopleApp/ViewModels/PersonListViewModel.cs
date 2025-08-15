using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiPeopleApp.Models;
using MauiPeopleApp.Services;
using MauiPeopleApp.Views;
using Plugin.Fingerprint.Abstractions;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MauiPeopleApp.ViewModels;

public partial class PersonListViewModel : BaseViewModel
{
    private readonly PersonService _personService;
    private readonly IFingerprint _fingerprint;

    public ObservableCollection<Person> People { get; } = new();

    public PersonListViewModel(PersonService personService, IFingerprint fingerprint)
    {
        Title = "People";
        _personService = personService;
        _fingerprint = fingerprint;
    }

    [ObservableProperty]
    private bool isRefreshing;

    [RelayCommand]
    private async Task OnRefreshing()
    {
        IsRefreshing = true;

        try
        {
            await LoadPeople();
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    public async Task InitializeAsync()
    {
        await LoadPeople();
    }

    [RelayCommand]
    private async Task LoadPeople()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            var cancellationToken = new CancellationTokenSource().Token;
            var request = new AuthenticationRequestConfiguration("Please use fingerprint to authenticate",
                "Don't want to show users.");
            var result = await _fingerprint.AuthenticateAsync(request, cancellationToken);

            if (!result.Authenticated) return;
            
            People.Clear();
            var people = await _personService.GetPeopleAsync();
            foreach (var person in people)
                People.Add(person);
        }
        catch (Exception ex)
        { 
            Debug.WriteLine(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task GoToDetails(Person person)
    {
        if (person == null) return;

        await Shell.Current.GoToAsync(nameof(PersonDetailPage), true, new Dictionary<string, object>
        {
            {"Person", person}
        });
    }
}