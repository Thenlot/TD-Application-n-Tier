namespace Bulleteo.Domain.Tests;

public class ForecastTests
{
    private readonly ForecastStepProviders _steps = new();

    [Theory]
    [InlineData("14/07/1789", 15, 28, 1, 1)]
    [InlineData("01/01/3050", -100, 2000, 75, 1)]
    public void ShouldPersistForecast(
        string rawDate,
        decimal min,
        decimal max,
        int code,
        int cityId)
        => _steps.GivenValidDataForAForecast(DateOnly.Parse(rawDate), min, max, code, cityId)
            .WhenWeCreateTheForecast()
            .ThenTheForecastIsCreated(DateOnly.Parse(rawDate), min, max, code);

    [Theory]
    [InlineData(1, 1, 2, 3)]
    [InlineData(2, 1, 2, 3)]
    [InlineData(3, 1, 2, 3)]
    public void ShouldFetchForecast(params int[] ids)
        => _steps.GivenExistingForecasts([.. ids.Skip(1)])
            .WhenWeFetchTheForecast(ids[0])
            .ThenTheForecastIsFetched(ids[0]);

    [Theory]
    [InlineData(typeof(KeyNotFoundException), -1, 1, 2, 3)]
    [InlineData(typeof(KeyNotFoundException), 0, 1, 2, 3)]
    [InlineData(typeof(KeyNotFoundException), 4, 1, 2, 3)]
    public void ShouldNotFetchForecast(Type expectedType, params int[] ids)
        => _steps.GivenExistingForecasts([.. ids.Skip(1)])
            .WhenWeFetchTheForecast(ids[0])
            .ThenTheForecastIsNotFetched(expectedType);

    [Fact]
    public void ShouldSelectForecasts()
        => _steps.GivenExistingForecasts([10, 20, 10, 40, 10])
            .WhenWeSelectTheForecast(10)
            .ThenTheForecastsAreSelected(3, 10);
}
