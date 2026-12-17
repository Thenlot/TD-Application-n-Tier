using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Repositories;

namespace Bulleteo.Domain.Requests;

public class SelectForecastsRequest(IForecastRepository repository)
{
    private DateOnly? _date;

    public SelectForecastsRequest Init(DateOnly? date)
    {
        _date = date;
        return this;
    }

    public Task<ForecastDTO[]> Run()
    {
        return repository.SelectAsync(_date);
    }
}
