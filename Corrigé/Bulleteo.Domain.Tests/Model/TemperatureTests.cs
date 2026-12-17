using Bulleteo.Domain.Model.ValueObjects;

namespace Bulleteo.Domain.Tests.Model;

public class TemperatureTests
{
    [Theory]
    [InlineData(12.3456789, 12.3)]
    [InlineData(98.7654, 98.8)]
    [InlineData(0, 0.0)]
    public void ShouldRoundValues(decimal raw, decimal expectedValue)
    {
        Temperature temperature = new(raw);

        Assert.Equal(temperature.Value, expectedValue);
    }

    [Fact]
    public void ShouldStringify()
    {
        Temperature temperature = new(27.8m);
        var expectedString = "27,8°C";

        Assert.Equal(expectedString, temperature.ToString());
    }

    [Fact]
    public void ShouldInstanciateFromInt()
    {
        int raw = 27;
        Temperature temperature = raw;

        Assert.Equal(raw, temperature);
    }

    [Fact]
    public void ShouldInstanciateFromDecimal()
    {
        decimal raw = 12.9m;
        Temperature temperature = raw;

        Assert.Equal(raw, temperature.Value);
    }
}
