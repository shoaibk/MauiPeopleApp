using MauiPeopleApp.Models;
using MauiPeopleApp.ViewModels;

namespace MauiPeopleApp.Views;

public partial class PersonDetailPage : ContentPage
{
    public PersonDetailPage()
    {
        InitializeComponent();
        
        // For now, create a mock person to display
        var person = new Person
        {
            Id = 1,
            First_Name = "John",
            Last_Name = "Doe",
            Email = "john.doe@example.com",
            Avatar = "https://via.placeholder.com/150/512BD4/FFFFFF?text=JD"
        };
        BindingContext = new PersonDetailViewModel(person);
    }
}
