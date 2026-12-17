namespace Bulleteo.Web;

public class WeatherApiClient(HttpClient httpClient)
{
    public Task<MeteoForecast?> GetForecastAsync(int dayNumber = 1, CancellationToken cancellationToken = default)
        => httpClient.GetFromJsonAsync<MeteoForecast>($"/forecast?dayNumber={dayNumber}", cancellationToken);
}

public record MeteoForecast(DateOnly Date, int Temperature)
{
    public string ImageSource => Temperature switch
    {
        < 0 => "/weather-icons/lowest.png",
        < 10 => "/weather-icons/low.png",
        < 20 => "/weather-icons/medium.png",
        < 30 => "/weather-icons/high.png",
        >= 30 => "/weather-icons/highest.png"
    };
}
