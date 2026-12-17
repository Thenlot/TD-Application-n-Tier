using Bulleteo.Domain.Contracts;

namespace Bulleteo.Domain.Model.ValueObjects;

public record Temperature(decimal Value) : AbstractValueObject<decimal>(Value)
{
    public const string UNIT_PREFIX = "°C";

    protected override decimal Sanitize(decimal raw) => Math.Round(raw, 1);

    public override string ToString() => $"{Value}{UNIT_PREFIX}";

    // Opérateur implicite pour assignation (ex: Temperature t = 38)
    public static implicit operator Temperature(int value) => new (value);
}
