using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Model.Entities;
using Bulleteo.Domain.Repositories;
using Bulleteo.Infrastructure.Model;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Net.Http.Json;

namespace Bulleteo.Infrastructure.Repositories;

public class ForecastApiAndSqliteRepository(
    BulleteoDBContext context,
    TimeProvider timeProvider,
    IHttpClientFactory factory) : IForecastRepository
{
    public async Task<ForecastDTO> FetchAsync(int id)
    {
        var source = await context.Forecasts.FindAsync(id)
            ?? throw new KeyNotFoundException();

        var entity = new Forecast(
            source.Id,
            source.Date,
            source.MinTemperature,
            source.MaxTemperature,
            source.WmoCode,
            source.CityId);

        var dto = new ForecastDTO
        {
            Id = entity.Id,
            CreatedOn = source.CreationDate.ToLocalTime(),
            LastUpdatedOn = source.ModificationDate.ToLocalTime(),
            Date = entity.Date,
            Min = entity.Min,
            Max = entity.Max,
            Description = entity.Code.Description,
            ImageKey = entity.Code.ImageKey,
            CityId = entity.CityId
        };

        return dto;
    }

    public Task<ForecastDTO[]> GetAllAsync()
    {
        return context.Forecasts
            .Select(source => new
            {
                Entity = new Forecast(
                source.Id,
                source.Date,
                source.MinTemperature,
                source.MaxTemperature,
                source.WmoCode,
                source.CityId),
                source.CreationDate,
                source.ModificationDate
            })
            .Select(data => new ForecastDTO
            {
                Id = data.Entity.Id,
                CreatedOn = data.CreationDate.ToLocalTime(),
                LastUpdatedOn = data.ModificationDate.ToLocalTime(),
                Date = data.Entity.Date,
                Min = data.Entity.Min,
                Max = data.Entity.Max,
                Description = data.Entity.Code.Description,
                ImageKey = data.Entity.Code.ImageKey,
                CityId = data.Entity.CityId
            })
            .ToArrayAsync();
    }

    public async Task<int> PersistAsync(Forecast entity)
    {
        var existingForecasts = await SelectAsync(entity.Date, entity.CityId);
        if (existingForecasts.Length != 0)
        {
            return existingForecasts.First().Id;
        }

        var now = timeProvider.GetUtcNow().DateTime;

        var source = new ForecastSource
        {
            CreationDate = now,
            ModificationDate = now,
            Date = entity.Date,
            MinTemperature = entity.Min,
            MaxTemperature = entity.Max,
            WmoCode = entity.Code,
            CityId = entity.CityId
        };

        var result = await context.Forecasts.AddAsync(source);
        await context.SaveChangesAsync();
        return result.Entity.Id;
    }

    public Task<ForecastDTO[]> SelectAsync(DateOnly? date, int? cityId)
    {
        var query = context.Forecasts.AsQueryable();

        if (date.HasValue)
            query = query.Where(forecast => forecast.Date == date);

        if (cityId.HasValue)
            query = query.Where(forecast => forecast.CityId == cityId);

        return query
            .Select(source => new
            {
                Entity = new Forecast(
                source.Id,
                source.Date,
                source.MinTemperature,
                source.MaxTemperature,
                source.WmoCode,
                source.CityId),
                source.CreationDate,
                source.ModificationDate
            })
            .Select(data => new ForecastDTO
            {
                Id = data.Entity.Id,
                CreatedOn = data.CreationDate.ToLocalTime(),
                LastUpdatedOn = data.ModificationDate.ToLocalTime(),
                Date = data.Entity.Date,
                Min = data.Entity.Min,
                Max = data.Entity.Max,
                Description = data.Entity.Code.Description,
                ImageKey = data.Entity.Code.ImageKey,
                CityId = data.Entity.CityId
            })
            .ToArrayAsync();
    }

    public async Task<bool> UpdateAsync(Forecast updatedEntity)
    {
        var source = await context.Forecasts.FindAsync(updatedEntity.Id)
            ?? throw new KeyNotFoundException();

        source.WmoCode = updatedEntity.Code;
        source.ModificationDate = timeProvider.GetUtcNow().DateTime;

        var result = await context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<Forecast[]> RetrieveExternalForecastsAsync(CityDTO[] cities)
    {
        if (cities.Length == 0)
            return [];

        var latitudes = cities
            .Select(c => c.Latitude.ToString("G", CultureInfo.InvariantCulture))
            .ToArray();
        var longitudes = cities
            .Select(c => c.Longitude.ToString("G", CultureInfo.InvariantCulture))
            .ToArray();

        var query = $"?latitude={string.Join(",", latitudes)}" +
                    $"&longitude={string.Join(",", longitudes)}" +
                    "&daily=weather_code,temperature_2m_max,temperature_2m_min" +
                    "&timezone=Europe%2FLondon";

        var client = factory.CreateClient("OpenMeteo");
        var openMeteoResponses = await client.GetFromJsonAsync<OpenMeteoResponse[]>(query)
            ?? throw new HttpRequestException("Failed to fetch forecasts from Open-Meteo");

        var forecasts = openMeteoResponses.Select((openMeteoResponse, index) =>
            new {
                CityId = cities[index].Id,
                DailyData = openMeteoResponses[index].Daily })
            .SelectMany(data =>
                data.DailyData.Time.Select((time, index) => new Forecast(
                    0,
                    DateOnly.Parse(time),
                    data.DailyData.Temperature_2M_Min[index],
                    data.DailyData.Temperature_2M_Max[index],
                    data.DailyData.Weather_Code[index],
                    data.CityId)))
            .ToArray();

        return forecasts;
    }
}
public record OpenMeteoResponse(
    double Latitude,
    double Longitude,
    int? LocationId,
    DailyData Daily);

public record DailyData(
    string[] Time,
    int[] Weather_Code,
    decimal[] Temperature_2M_Max,
    decimal[] Temperature_2M_Min);
