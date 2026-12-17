using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Repositories;

namespace Bulleteo.Domain.Requests;

public class FetchCityRequest(ICityRepository repository)
{
    private int? _id;

    public FetchCityRequest Init(int id)
    {
        _id = id;
        return this;
    }

    public Task<CityDTO> Run()
    {
        if (_id == null)
            throw new ArgumentException();

        return repository.FetchAsync(_id.Value);
    }
}
