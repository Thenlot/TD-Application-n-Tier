using Bulleteo.Domain.Contracts;
using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Model.Entities;

namespace Bulleteo.Domain.Repositories;

public interface ICityRepository : IRepository<City, CityDTO> { }

public class CityRepositoryMock(TimeProvider timeProvider) : ICityRepository
{
    public readonly List<CityDTO> Context = [];

    public Task<CityDTO> FetchAsync(int id)
    {
        var city = Context.FirstOrDefault(f => f.Id == id)
            ?? throw new KeyNotFoundException();

        return Task.FromResult(city);
    }

    public Task<int> PersistAsync(City entity)
    {
        int id = Context.Count + 1;
        var now = timeProvider.GetLocalNow().Date;

        var dto = new CityDTO().WithDates(now, now).WithEntity(entity);
        dto.Id = id;
        Context.Add(dto);

        return Task.FromResult(id);
    }

    public Task<CityDTO[]> GetAllAsync() => Task.FromResult(Context.ToArray());

    public async Task<bool> UpdateAsync(City updatedEntity)
    {
        var index = Context.FindIndex(f => f.Id == updatedEntity.Id);

        if (index == -1) return false;

        var source = await FetchAsync(updatedEntity.Id);
        var dto = new CityDTO()
            .WithDates(source.CreatedOn, timeProvider.GetLocalNow().Date)
            .WithEntity(updatedEntity);
        Context[index] = dto;

        return true;
    }
}
