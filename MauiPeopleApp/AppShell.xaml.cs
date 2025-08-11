using MauiPeopleApp.Views;
using MauiPeopleApp.Services;

namespace MauiPeopleApp;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        Routing.RegisterRoute("PersonDetail", typeof(PersonDetailPage));
        
        // Set the default route after initialization
        this.Loaded += (sender, e) =>
        {
            if (CurrentItem == null)
            {
                CurrentItem = Items.FirstOrDefault(x => x.Route == "Login");
            }
        };
    }
}