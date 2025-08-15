using CommunityToolkit.Mvvm.ComponentModel;
using MauiPeopleApp.Models;

namespace MauiPeopleApp.ViewModels;

[QueryProperty(nameof(Person), "Person")]
public partial class PersonDetailViewModel : BaseViewModel
{
    public PersonDetailViewModel()
    {
        
    }

    [ObservableProperty]
    private Person person;

    partial void OnPersonChanged(Person value)
    {
        Title = value.FullName;
    }
}