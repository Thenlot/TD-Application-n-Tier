using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Repositories;
using System.Text;

namespace Bulleteo.Domain.Requests;

public class SelectCitiesRequest(ICityRepository repository)
{
    private string? _nameTerm;

    public SelectCitiesRequest Init(string? nameTerm)
    {
        _nameTerm = nameTerm;
        return this;
    }

    public async Task<CityDTO[]> Run()
    {
        var cities = await repository.GetAllAsync();

        if (string.IsNullOrWhiteSpace(_nameTerm))
            return cities;

        var normalizedTerm = _nameTerm
            .Normalize(NormalizationForm.FormD)
            .Replace(" ", "")
            .ToLowerInvariant();

        return [.. cities
            .Where(city => city.Name
                .Normalize(NormalizationForm.FormD)
                .Replace(" ", "")
                .Contains(normalizedTerm, StringComparison.InvariantCultureIgnoreCase))];
    }
}
