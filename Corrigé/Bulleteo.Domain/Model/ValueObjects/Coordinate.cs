using Bulleteo.Domain.Contracts;

namespace Bulleteo.Domain.Model.ValueObjects;

public record Coordinate((decimal Latitude, decimal Longitude) Value) : AbstractValueObject<(decimal Latitude, decimal Longitude)>(Value)
{
    private const decimal MIN_LATITUDE = -90m;
    private const decimal MAX_LATITUDE = 90m;

    private const decimal MIN_LONGITUDE = -180m;
    private const decimal MAX_LONGITUDE = 180m;

    public decimal Latitude => Value.Latitude;
    public decimal Longitude => Value.Longitude;

    protected override (decimal, decimal) Sanitize((decimal, decimal) raw)
    {
        var (latitude, longitude) = raw;

        if (latitude < MIN_LATITUDE || latitude > MAX_LATITUDE)
            throw new ArgumentException($"Latitude doit être entre {MIN_LATITUDE}° et {MAX_LATITUDE}°");

        if (longitude < MIN_LONGITUDE || longitude > MAX_LONGITUDE)
            throw new ArgumentException($"Longitude doit être entre {MIN_LONGITUDE}° et {MAX_LONGITUDE}°");

        return (Math.Round(latitude, 6), Math.Round(longitude, 6));
    }

    public Coordinate(decimal latitude, decimal longitude) : this((latitude, longitude))
    { }

    public override string ToString() => $"{Latitude:F6}, {Longitude:F6}";
}
