using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Repositories;

namespace Bulleteo.Domain.Requests;

public class SelectForecastsRequest(IForecastRepository repository)
{
    private DateOnly? _date;
    private int? _cityId;

    public SelectForecastsRequest Init(DateOnly? date, int? cityId)
    {
        _date = date;
        _cityId = cityId;

        return this;
    }

    public Task<ForecastDTO[]> Run()
    {
        return repository.SelectAsync(_date, _cityId);
    }
}
