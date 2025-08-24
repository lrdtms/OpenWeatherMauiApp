using Microsoft.Extensions.Logging;
using OpenWeatherMauiApp.Views;
using OpenWeatherMauiApp.Services;
using OpenWeatherMauiApp.ViewModels;


namespace OpenWeatherMauiApp
{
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

            // Register HttpClient for DI
            builder.Services.AddSingleton(new HttpClient());

            // Register Services
            builder.Services.AddSingleton<IWeatherService, OpenWeatherService>();
            builder.Services.AddSingleton<ILocationService, DeviceLocationService>();

            // Register ViewModels
            builder.Services.AddSingleton<WeatherViewModel>();
            builder.Services.AddSingleton<ForecastViewModel>();

            // Register Views
            builder.Services.AddSingleton<WeatherPage>();
            builder.Services.AddSingleton<ForecastPage>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
