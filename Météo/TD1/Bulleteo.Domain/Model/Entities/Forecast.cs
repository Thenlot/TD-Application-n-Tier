using Bulleteo.Domain.Contracts;
using Bulleteo.Domain.Model.ValueObjects;

namespace Bulleteo.Domain.Model.Entities;

public class Forecast(
    int id,
    DateOnly date,
    decimal minTemperature,
    decimal maxTemperature,
    int wmoCode) : AbstractEntity(id)
{
    public DateOnly Date { get; init; } = date;
    public Temperature Min { get; init; } = new (minTemperature);
    public Temperature Max { get; init; } = new (maxTemperature);
    public WMOCode Code { get; init; } = new(wmoCode);
}
