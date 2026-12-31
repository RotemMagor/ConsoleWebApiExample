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
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
        builder.RegisterService().RegisterViewModel();

#if DEBUG
        builder.Logging.AddDebug();
       
#endif

        return builder.Build();
    }
    public static MauiAppBuilder RegisterService(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<ViewModels.TodosPageViewModel>();
        builder.Services.AddTransient<ViewModels.PostPageViewModel>();
        builder.Services.AddSingleton<Services.Service>();
        builder.Services.AddTransient<Views.PostPage>();
        return builder;
    }

    public static MauiAppBuilder RegisterViewModel(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<ViewModels.TodosPageViewModel>();
        return builder;
    }
}