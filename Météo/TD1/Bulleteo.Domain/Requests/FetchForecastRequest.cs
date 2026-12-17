using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Repositories;

namespace Bulleteo.Domain.Requests;

public class FetchForecastRequest(IForecastRepository repository)
{
    private int? _id;

    public FetchForecastRequest Init(int id)
    {
        _id = id;
        return this;
    }

    public Task<ForecastDTO> Run()
    {
        if (_id == null)
            throw new ArgumentException();

        return repository.FetchAsync(_id.Value);
    }
}
