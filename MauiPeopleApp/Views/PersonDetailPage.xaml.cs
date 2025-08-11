using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MauiPeopleApp.Models;

namespace MauiPeopleApp.Views;

[QueryProperty(nameof(Person), "Person")]
public partial class PersonDetailPage : ContentPage
{
    private Person _person;

    public PersonDetailPage()
    {
        InitializeComponent();
        BindingContext = this; 
    }

    public Person Person
    {
        get => _person;
        set
        {
            _person = value;
            OnPropertyChanged(nameof(Person)); 
        }
    }
}