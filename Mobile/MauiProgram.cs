using Microsoft.Extensions.Logging;
using Mobile.Data;
using Mobile.ViewModels;
using Mobile.Views;

namespace Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
        
        builder.Services.AddSingleton<DatabaseService>(s =>
        {
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "Database", "Finora.db"
            );
                
            Directory.CreateDirectory(
                Path.GetDirectoryName(dbPath)!
            );
                
            return new DatabaseService(dbPath);
        });

        builder.Services.AddSingleton<FeedbackService>();

        
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainPage>();
        

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}