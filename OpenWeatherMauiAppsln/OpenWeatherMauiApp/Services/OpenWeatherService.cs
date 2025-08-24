using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;
using OpenWeatherMauiApp.Models;

namespace OpenWeatherMauiApp.Services;

public class OpenWeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private const string ApiKey = "0c19e42c4114aba4d83627494bdcdb4a"; // replace with your key
    private const string BaseUrl = "https://api.openweathermap.org/data/2.5/";

    public OpenWeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WeatherInfo?> GetCurrentWeatherAsync(double latitude, double longitude)
    {
        var url = $"{BaseUrl}weather?lat={latitude}&lon={longitude}&appid={ApiKey}&units=metric";
        Console.WriteLine($">>> Requesting URL: {url}");

        try
        {
            var result = await _httpClient.GetFromJsonAsync<OpenWeatherResponse>(url);
            Console.WriteLine(result == null
                ? ">>> API returned NULL"
                : ">>> API returned data successfully");

            if (result == null) return null;

            return new WeatherInfo
            {
                City = result.Name,
                Temperature = result.Main.Temp,
                Description = result.Weather.FirstOrDefault()?.Description ?? "",
                Humidity = result.Main.Humidity,
                WindSpeed = result.Wind.Speed,
                Icon = result.Weather.FirstOrDefault()?.Icon ?? ""
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine(">>> ERROR in GetCurrentWeatherAsync:");
            Console.WriteLine(ex);
            return null;
        }
    }


    public async Task<IEnumerable<ForecastInfo>> GetForecastAsync(double latitude, double longitude)
    {
        var url = $"{BaseUrl}forecast?lat={latitude}&lon={longitude}&appid={ApiKey}&units=metric";
        var result = await _httpClient.GetFromJsonAsync<OpenWeatherForecastResponse>(url);

        return result?.List.Select(item => new ForecastInfo
        {
            Date = DateTimeOffset.FromUnixTimeSeconds(item.Dt).DateTime,
            Temperature = item.Main.Temp,
            Description = item.Weather.FirstOrDefault()?.Description ?? "",
            Icon = item.Weather.FirstOrDefault()?.Icon ?? ""
        }) ?? Enumerable.Empty<ForecastInfo>();
    }

    // Internal DTOs to map OpenWeather’s JSON
    private class OpenWeatherResponse
    {
        public string Name { get; set; } = string.Empty;
        public MainInfo Main { get; set; } = new();
        public List<WeatherDescription> Weather { get; set; } = new();
        public WindInfo Wind { get; set; } = new();

        public class MainInfo
        {
            public double Temp { get; set; }
            public double Humidity { get; set; }
        }

        public class WeatherDescription
        {
            public string Description { get; set; } = string.Empty;
            public string Icon { get; set; } = string.Empty;
        }

        public class WindInfo
        {
            public double Speed { get; set; }
        }
    }

    private class OpenWeatherForecastResponse
    {
        public List<ForecastItem> List { get; set; } = new();

        public class ForecastItem
        {
            public long Dt { get; set; }
            public MainInfo Main { get; set; } = new();
            public List<OpenWeatherResponse.WeatherDescription> Weather { get; set; } = new();
        }

        public class MainInfo
        {
            public double Temp { get; set; }
        }
    }
}
