using Bulleteo.Domain.Contracts;
using Bulleteo.Domain.Model.ValueObjects;

namespace Bulleteo.Domain.Model.Entities;

public class Forecast(
    int id,
    DateOnly date,
    decimal minTemperature,
    decimal maxTemperature,
    int wmoCode,
    int cityId) : AbstractEntity(id)
{
    public DateOnly Date { get; init; } = date;
    public Temperature Min { get; init; } = new (minTemperature);
    public Temperature Max { get; init; } = new (maxTemperature);
    public WMOCode Code { get; init; } = new(wmoCode);

    public int CityId { get; init; } = cityId;
}
