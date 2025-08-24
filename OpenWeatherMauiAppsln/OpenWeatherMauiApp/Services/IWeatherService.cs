using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenWeatherMauiApp.Models;

namespace OpenWeatherMauiApp.Services;

public interface IWeatherService
{
    Task<WeatherInfo?> GetCurrentWeatherAsync(double latitude, double longitude);
    Task<IEnumerable<ForecastInfo>> GetForecastAsync(double latitude, double longitude);
}

