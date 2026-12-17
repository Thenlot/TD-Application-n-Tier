using Bulleteo.Domain.Contracts;
using Bulleteo.Domain.Model.ValueObjects;

namespace Bulleteo.Domain.Model.Entities;

public class City(
    int id,
    string name,
    decimal latitude,
    decimal longitude) : AbstractEntity(id)
{
    public string Name { get; init; } = name;
    public Coordinate Coordinate { get; init; } = new(latitude, longitude);
}
