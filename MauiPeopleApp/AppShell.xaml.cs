using MauiPeopleApp.Views;

namespace MauiPeopleApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("PersonDetailPage", typeof(PersonDetailPage));
        Routing.RegisterRoute("People", typeof(PersonListPage));
        Routing.RegisterRoute("Login", typeof(LoginPage));
    }
}