using Bulleteo.Domain.Repositories;

namespace Bulleteo.Domain.Requests.Admin;

public class FetchDataAdminCommand(
    IForecastRepository forecastRepository,
    ICityRepository cityRepository)
{

    public async Task<int> Run()
    {
        var availableCities = await cityRepository.GetAllAsync();
        var externalForecasts = await forecastRepository.RetrieveExternalForecastsAsync(availableCities);

        var count = 0;
        foreach (var externalForecast in externalForecasts)
        {
            await forecastRepository.PersistAsync(externalForecast);
            count++;
        }
        return count;
    }
}
