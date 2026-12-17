using Bulleteo.Domain.Model.DTOs;

namespace Bulleteo.Web;

public class BulleteoApiClient(HttpClient httpClient)
{
    public Task<ForecastDTO[]?> GetForecastAsync(DateOnly date, CancellationToken cancellationToken = default)
        => httpClient.GetFromJsonAsync<ForecastDTO[]?>(
            $"/api/v1/forecasts?date={date.ToString("yyyy-MM-dd")}",
            cancellationToken);
}
