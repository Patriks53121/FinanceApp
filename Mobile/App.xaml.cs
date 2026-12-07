using Microsoft.Extensions.DependencyInjection;
using Mobile.Data;

namespace Mobile;

public partial class App : Application
{
    public App(DatabaseService databaseService)
    {
        InitializeComponent();

        InitializeDatabase(databaseService);
        
    }
    
    private async void InitializeDatabase(DatabaseService databaseService)
    {
        await databaseService.InitializeAsync();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}