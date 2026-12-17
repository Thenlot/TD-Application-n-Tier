using Bulleteo.Domain.Model.DTOs;

namespace Bulleteo.Web;

public class BulleteoApiClient(HttpClient httpClient)
{
    public Task<ForecastDTO[]?> GetForecastAsync(DateOnly date, int cityId, CancellationToken cancellationToken = default)
        => httpClient.GetFromJsonAsync<ForecastDTO[]?>(
            $"/api/v1/forecasts?date={date:yyyy-MM-dd}&cityId={cityId}",
            cancellationToken);

    public Task<CityDTO[]?> GetCitiesAsync(CancellationToken cancellationToken = default)
        => httpClient.GetFromJsonAsync<CityDTO[]?>(
            $"/api/v1/cities",
            cancellationToken);
}
