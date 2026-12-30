using Microsoft.Extensions.Logging;
using WebServiceExample.Views;
using WebServiceExample.Services;

namespace WebServiceExample;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .Service() // <-- כאן אנחנו קוראים לפונקציה שלך
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
    public static MauiAppBuilder Service(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<ViewModels.TodosPageViewModel>();
        builder.Services.AddTransient<ViewModels.PostPageViewModel>();
        builder.Services.AddSingleton<Services.Service>();
        builder.Services.AddTransient<Views.PostPage>();
        return builder;
    }
}