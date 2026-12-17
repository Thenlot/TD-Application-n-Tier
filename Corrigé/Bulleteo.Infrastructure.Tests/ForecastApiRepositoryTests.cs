using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Model.ValueObjects;
using Bulleteo.Infrastructure.Model;
using Bulleteo.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Bulleteo.Infrastructure.Tests;

public class ForecastApiRepositoryTests
{
    private readonly BulleteoDBContext _context;
    private readonly ForecastApiAndSqliteRepository _repository;
    private readonly MockHttpMessageHandler _mockHandler;

    private CitySource _city;
    private ForecastSource _forecast;

    public ForecastApiRepositoryTests()
    {
        var connection = new SqliteConnection("Data Source=:memory:;");
        connection.Open();

        var optionBuilder = new DbContextOptionsBuilder<BulleteoDBContext>();
        optionBuilder.UseSqlite(connection);
        _context = new BulleteoDBContext(optionBuilder.Options);

        _context.Database.EnsureCreated();

        _mockHandler = new MockHttpMessageHandler();
        
        _repository = new ForecastApiAndSqliteRepository(
            _context,
            TimeProvider.System,
            new TestHttpClientFactory(_mockHandler));

        SetFixture().GetAwaiter().GetResult();
    }

    private async Task SetFixture()
    {
        var creationDate = new DateTime(2026, 6, 25).ToUniversalTime();

        _city = new CitySource
        {
            CreationDate = creationDate,
            ModificationDate = creationDate.AddDays(2),
            Name = "entityName",
            Latitude = 45,
            Longitude = 50
        };

        await _context.Cities.AddAsync(_city);
        await _context.SaveChangesAsync();

        int[] codes = [0, 1, 2, 51, 71, 48, 82];
        for (int i = 0; i < 7; i++)
        {
            _forecast = new ForecastSource
            {
                CreationDate = creationDate.AddDays(i),
                ModificationDate = creationDate.AddDays(2 + i),
                Date = new DateOnly(2026, 10, 20 + i),
                MinTemperature = 10 + i,
                MaxTemperature = 20 + i,
                WmoCode = codes[i],
                CityId = _city.Id
            };
            await _context.Forecasts.AddAsync(_forecast);
        }
        await _context.SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldCallExternalApiWithGoodParameters()
    {
        Assert.Empty(_mockHandler.Requests);

        CityDTO[] cities =
        [
            new CityDTO{ Name="CityA", Latitude = 45.123456m, Longitude = -100.654321m },
            new CityDTO{ Name="CityB", Latitude = -5, Longitude = 12 },
            new CityDTO{ Name="CityC", Latitude = 0, Longitude = 0 }
        ];

        await Assert.ThrowsAsync<JsonException>(() => _repository.RetrieveExternalForecastsAsync(cities));

        Assert.Single(_mockHandler.Requests);
        
        var request = _mockHandler.Requests[0];
        Assert.NotNull(request.RequestUri);
        Assert.StartsWith("https://api.open-meteo.com/v1/forecast", request.RequestUri.ToString());

        var queryString = request.RequestUri.Query;
        Assert.Contains("latitude=45.123456,-5,0", queryString);
        Assert.Contains("longitude=-100.654321,12,0", queryString);
        Assert.Contains("daily=weather_code,temperature_2m_max,temperature_2m_min", queryString);
        Assert.Contains("timezone=Europe%2FLondon", queryString);
    }

    [Fact]
    public async Task ShouldFetch()
    {
        var forecast = await _repository.FetchAsync(_forecast.Id);

        Assert.NotNull(forecast);
        Assert.Equal(_forecast.Id, forecast.Id);
        Assert.Equal(_forecast.CreationDate.ToLocalTime(), forecast.CreatedOn);
        Assert.Equal(_forecast.ModificationDate.ToLocalTime(), forecast.LastUpdatedOn);
        Assert.Equal(_forecast.Date, forecast.Date);
        Assert.Equal(_forecast.MinTemperature, forecast.Min);
        Assert.Equal(_forecast.MaxTemperature, forecast.Max);
        Assert.Equal(_forecast.CityId, forecast.CityId);

        var code = new WMOCode(_forecast.WmoCode);
        Assert.Equal(code.Description, forecast.Description);
        Assert.Equal(code.ImageKey, forecast.ImageKey);
    }

    [Fact]
    public async Task ShouldGetAll()
    {
        var forecasts = await _repository.GetAllAsync();

        Assert.NotNull(forecasts);
        Assert.Equal(7, forecasts.Length);
    }
}
