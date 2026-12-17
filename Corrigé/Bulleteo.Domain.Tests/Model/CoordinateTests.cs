using Bulleteo.Domain.Model.ValueObjects;

namespace Bulleteo.Domain.Tests.Model;

public class CoordinateTests
{
    [Theory]
    [InlineData(-90.1, 0)]
    [InlineData(90.1, 0)]
    [InlineData(0, -180.1)]
    [InlineData(0, 180.1)]
    [InlineData(-200, -200)]
    [InlineData(200, -200)]
    [InlineData(-200, 200)]
    [InlineData(200, 200)]
    public void ShouldNotInstanciateWithBadValues(decimal latitude, decimal longitude)
    {
        Assert.Throws<ArgumentException>(() => new Coordinate(latitude, longitude));
    }

    [Theory]
    [InlineData(1.123456789, 0, 1.123457, 0)]
    [InlineData(0, 1.23456789, 0, 1.234568)]
    [InlineData(1.123456789, 98.7654321, 1.123457, 98.765432)]
    [InlineData(89.999999999999, -179.9999999999, 90.000000, -180.000000)]
    [InlineData(-89.999999999999, -179.9999999999999999, -90.000000, -180.000000)]
    public void ShouldRoundValues(
        decimal latitude, decimal longitude,
        decimal expectedLatitude, decimal expectedLongitude)
    {
        Coordinate coordinate = new(latitude, longitude);

        Assert.Equal(expectedLatitude, coordinate.Latitude);
        Assert.Equal(expectedLongitude, coordinate.Longitude);
    }

    [Fact]
    public void ShouldStringify()
    {
        Coordinate coordinate = new(-45, 100);
        var expectedString = "-45,000000, 100,000000";
        
        Assert.Equal(expectedString, coordinate.ToString());
    }
}
