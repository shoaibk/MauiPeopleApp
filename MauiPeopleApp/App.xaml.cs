namespace MauiPeopleApp;

public partial class App : Application
{
    public App(IServiceProvider serviceProvider)
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var serviceProvider = Handler?.MauiContext?.Services;
        if (serviceProvider == null)
        {
            throw new InvalidOperationException("Service provider is not available");
        }
        return new Window(serviceProvider.GetRequiredService<AppShell>());
    }
}