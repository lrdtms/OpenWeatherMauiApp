using OpenWeatherMauiApp.ViewModels;

namespace OpenWeatherMauiApp.Views;

public partial class WeatherPage : ContentPage
{
    private readonly WeatherViewModel _viewModel;

    public WeatherPage(WeatherViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Correct property name
        if (_viewModel.CurrentWeather == null)
            await _viewModel.LoadWeatherAsync();
    }

}