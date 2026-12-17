using Bulleteo.Domain.Contracts;
using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Model.Entities;

namespace Bulleteo.Domain.Repositories;

public interface IForecastRepository : IRepository<Forecast, ForecastDTO> { }

public class ForecastRepositoryMock : IForecastRepository
{
    private readonly List<ForecastDTO> Context = [];

    public Task<ForecastDTO> FetchAsync(int id)
    {
        var forecast = Context.FirstOrDefault(f => f.Id == id)
            ?? throw new KeyNotFoundException();

        return Task.FromResult(forecast);
    }

    public Task<int> PersistAsync(Forecast entity)
    {
        int id = Context.Count + 1;
        var now = DateTime.UtcNow;

        var dto = new ForecastDTO().WithDates(now, now).WithEntity(entity);
        dto.Id = id;
        Context.Add(dto);

        return Task.FromResult(id);
    }

    public Task<ForecastDTO[]> SelectAsync(DateOnly? date)
    {
        IQueryable<ForecastDTO> query = Context.AsQueryable();

        if (date.HasValue)
            query = query.Where(f => f.Date == date.Value);

        return Task.FromResult(query.ToArray());
    }

    public async Task<bool> UpdateAsync(Forecast updatedEntity)
    {
        var index = Context.FindIndex(f => f.Id == updatedEntity.Id);

        if (index == -1) return false;

        var source = await FetchAsync(updatedEntity.Id);
        var dto = new ForecastDTO()
            .WithDates(source.CreatedOn, DateTime.UtcNow)
            .WithEntity(updatedEntity);
        Context[index] = dto;

        return true;
    }
}
