using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Model.Entities;
using Bulleteo.Domain.Repositories;

namespace Bulleteo.Domain.Requests;

public class CreateForecastRequest(IForecastRepository repository)
{
    private Forecast? _forecast;

    public CreateForecastRequest Init(
        DateOnly date,
        decimal minTemperature,
        decimal maxTemperature,
        int wmoCode)
    {
        _forecast = new(0, date, minTemperature, maxTemperature, wmoCode);
        return this;
    }

    public async Task<ForecastDTO> Run()
    {
        if (_forecast == null)
            throw new ArgumentException();

        var id = await repository.PersistAsync(_forecast);
        var result = await repository.FetchAsync(id);
        return result;
    }
}
