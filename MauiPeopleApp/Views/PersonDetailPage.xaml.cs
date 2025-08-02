using MauiPeopleApp.Models;
using MauiPeopleApp.ViewModels;

namespace MauiPeopleApp.Views;

[QueryProperty(nameof(Person), "Person")]
public partial class PersonDetailPage : ContentPage
{
    public Person Person { get; set; }

    public PersonDetailPage()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        if (Person != null)
        {
            BindingContext = new PersonDetailViewModel(Person);
        }
    }
}