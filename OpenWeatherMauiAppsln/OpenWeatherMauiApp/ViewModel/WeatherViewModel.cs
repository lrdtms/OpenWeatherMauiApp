using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using OpenWeatherMauiApp.Models;
using OpenWeatherMauiApp.Services;

namespace OpenWeatherMauiApp.ViewModels;

public class WeatherViewModel : BaseViewModel
{
    private readonly IWeatherService _weatherService;
    private readonly ILocationService _locationService;

    private WeatherInfo? _currentWeather;
    public WeatherInfo? CurrentWeather
    {
        get => _currentWeather;
        set
        {
            if (SetProperty(ref _currentWeather, value))
            {
                OnPropertyChanged(nameof(IconUrl));
            }
        }
    }

    public string IconUrl => CurrentWeather?.Icon != null 
        ? $"https://openweathermap.org/img/wn/{CurrentWeather.Icon}@2x.png"
        : string.Empty;

    public ICommand LoadWeatherCommand { get; }

    public WeatherViewModel(IWeatherService weatherService, ILocationService locationService)
    {
        Console.WriteLine(">>> WeatherViewModel CONSTRUCTOR CALLED");
        _weatherService = weatherService;
        _locationService = locationService;

        Title = "Current Weather";
        LoadWeatherCommand = new Command(async () => await LoadWeatherAsync());
    }

    public async Task LoadWeatherAsync()
    {
        Console.WriteLine(">>> LoadWeatherAsync CALLED");

        if (IsBusy)
        {
            Console.WriteLine(">>> Skipping, already busy");
            return;
        }

        try
        {
            IsBusy = true;
            Console.WriteLine(">>> Getting location...");

            var location = await _locationService.GetCurrentLocationAsync();
            Console.WriteLine($">>> Location: {location.Latitude}, {location.Longitude}");

            CurrentWeather = await _weatherService.GetCurrentWeatherAsync(location.Latitude, location.Longitude);

            if (CurrentWeather == null)
            {
                Console.WriteLine(">>> WeatherService returned NULL");
            }
            else
            {
                Console.WriteLine($">>> Weather loaded: {CurrentWeather.City} {CurrentWeather.Temperature}°C");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(">>> ERROR in LoadWeatherAsync:");
            Console.WriteLine(ex);
        }
        finally
        {
            IsBusy = false;
            Console.WriteLine(">>> LoadWeatherAsync FINISHED");
        }
    }


}

