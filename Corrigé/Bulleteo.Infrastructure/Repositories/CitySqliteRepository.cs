using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Model.Entities;
using Bulleteo.Domain.Repositories;
using Bulleteo.Infrastructure.Model;
using Microsoft.EntityFrameworkCore;

namespace Bulleteo.Infrastructure.Repositories;

public class CitySqliteRepository(BulleteoDBContext context, TimeProvider timeProvider) : ICityRepository
{
    public async Task<CityDTO> FetchAsync(int id)
    {
        var source = await context.Cities.FindAsync(id)
            ?? throw new KeyNotFoundException();

        var entity = new City(
            source.Id,
            source.Name,
            source.Latitude,
            source.Longitude);

        var dto = new CityDTO
        {
            Id = entity.Id,
            CreatedOn = source.CreationDate.ToLocalTime(),
            LastUpdatedOn = source.ModificationDate.ToLocalTime(),
            Name = entity.Name,
            Latitude = entity.Coordinate.Latitude,
            Longitude = entity.Coordinate.Longitude
        };

        return dto;
    }

    public Task<CityDTO[]> GetAllAsync()
    {
        return context.Cities
            .Select(source => new {
                Entity = new City(
                source.Id,
                source.Name,
                source.Latitude,
                source.Longitude),
                source.CreationDate,
                source.ModificationDate })
            .Select(data => new CityDTO {
                Id = data.Entity.Id,
                CreatedOn = data.CreationDate.ToLocalTime(),
                LastUpdatedOn = data.ModificationDate.ToLocalTime(),
                Name = data.Entity.Name,
                Latitude = data.Entity.Coordinate.Latitude,
                Longitude = data.Entity.Coordinate.Longitude })
            .ToArrayAsync();
    }

    public async Task<int> PersistAsync(City entity)
    {
        var now = timeProvider.GetUtcNow().DateTime;

        var source = new CitySource
        {
            CreationDate = now,
            ModificationDate = now,
            Name = entity.Name,
            Latitude = entity.Coordinate.Latitude,
            Longitude = entity.Coordinate.Longitude
        };

        var result = await context.Cities.AddAsync(source);
        await context.SaveChangesAsync();
        return result.Entity.Id;
    }

    public async Task<bool> UpdateAsync(City updatedEntity)
    {
        var source = await context.Cities.FindAsync(updatedEntity.Id)
            ?? throw new KeyNotFoundException();

        source.Name = updatedEntity.Name;
        source.ModificationDate = timeProvider.GetUtcNow().DateTime;

        var result = await context.SaveChangesAsync();
        return result > 0;
    }
}
