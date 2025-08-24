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
        set => SetProperty(ref _currentWeather, value);
    }

    public ICommand LoadWeatherCommand { get; }

    public WeatherViewModel(IWeatherService weatherService, ILocationService locationService)
    {
        _weatherService = weatherService;
        _locationService = locationService;

        Title = "Current Weather";
        LoadWeatherCommand = new Command(async () => await LoadWeatherAsync());
    }

    public async Task LoadWeatherAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            // Get GPS location
            var location = await _locationService.GetCurrentLocationAsync();

            // Tuples are value types, no need to check for null
            CurrentWeather = await _weatherService.GetCurrentWeatherAsync(location.Latitude, location.Longitude);
        }
        catch (Exception ex)
        {
            // TODO: handle error (logging or UI alert)
            Console.WriteLine(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

}

