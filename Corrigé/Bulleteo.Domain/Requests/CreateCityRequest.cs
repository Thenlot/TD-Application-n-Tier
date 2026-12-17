using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Model.Entities;
using Bulleteo.Domain.Repositories;

namespace Bulleteo.Domain.Requests;

public class CreateCityRequest(ICityRepository repository)
{
    private City? _city;

    public CreateCityRequest Init(
        string name,
        decimal latitude,
        decimal longitude)
    {
        _city = new(0, name, latitude, longitude);
        return this;
    }

    public async Task<CityDTO> Run()
    {
        if (_city == null)
            throw new ArgumentException();

        var id = await repository.PersistAsync(_city);
        var result = await repository.FetchAsync(id);
        return result;
    }
}
