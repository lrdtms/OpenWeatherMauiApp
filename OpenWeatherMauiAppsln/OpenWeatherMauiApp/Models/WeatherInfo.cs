using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenWeatherMauiApp.Models;

public class WeatherInfo
{
    public string City { get; set; } = string.Empty;
    public double Temperature { get; set; } // Celsius
    public string Description { get; set; } = string.Empty;
    public double Humidity { get; set; }
    public double WindSpeed { get; set; }
    public string Icon { get; set; } = string.Empty; // OpenWeather icon code
}

