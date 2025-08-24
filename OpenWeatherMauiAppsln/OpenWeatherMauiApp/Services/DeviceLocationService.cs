using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Devices.Sensors;

namespace OpenWeatherMauiApp.Services;

public class DeviceLocationService : ILocationService
{
    public async Task<(double Latitude, double Longitude)> GetCurrentLocationAsync()
    {
        var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
        var location = await Geolocation.Default.GetLocationAsync(request);

        if (location == null)
            throw new Exception("Unable to get location.");

        return (location.Latitude, location.Longitude);
    }
}
