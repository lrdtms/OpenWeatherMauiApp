using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenWeatherMauiApp.Models;
using OpenWeatherMauiApp.Services;

namespace OpenWeatherMauiApp.ViewModels;

public class ForecastViewModel : BaseViewModel
{
    private readonly IWeatherService _weatherService;
    private readonly ILocationService _locationService;

    private List<ForecastInfo>? _forecast;
    public List<ForecastInfo>? Forecast
    {
        get => _forecast;
        set => SetProperty(ref _forecast, value);
    }

    public ForecastViewModel(IWeatherService weatherService, ILocationService locationService)
    {
        _weatherService = weatherService;
        _locationService = locationService;
        Title = "Forecast";
    }

    public async Task LoadForecastAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;

            // Get GPS location
            var location = await _locationService.GetCurrentLocationAsync();

            // Tuples are value types, no need to check for null
            Forecast = (await _weatherService.GetForecastAsync(location.Latitude, location.Longitude)).ToList();
        }
        finally
        {
            IsBusy = false;
        }
    }

}

