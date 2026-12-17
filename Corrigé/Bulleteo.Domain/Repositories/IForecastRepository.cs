using Bulleteo.Domain.Contracts;
using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Model.Entities;

namespace Bulleteo.Domain.Repositories;

public interface IForecastRepository : IRepository<Forecast, ForecastDTO>
{
    Task<ForecastDTO[]> SelectAsync(DateOnly? date, int? cityId);

    Task<Forecast[]> RetrieveExternalForecastsAsync(CityDTO[] cities);
}

public class ForecastRepositoryMock(TimeProvider timeProvider) : IForecastRepository
{
    public readonly List<ForecastDTO> Context = [];

    public Task<ForecastDTO> FetchAsync(int id)
    {
        var forecast = Context.FirstOrDefault(f => f.Id == id)
            ?? throw new KeyNotFoundException();

        return Task.FromResult(forecast);
    }

    public Task<int> PersistAsync(Forecast entity)
    {
        int id = Context.Count + 1;
        var now = timeProvider.GetLocalNow().Date;

        var dto = new ForecastDTO().WithDates(now, now).WithEntity(entity);
        dto.Id = id;
        Context.Add(dto);

        return Task.FromResult(id);
    }

    public Task<ForecastDTO[]> GetAllAsync() => QueryAsync();

    public Task<ForecastDTO[]> SelectAsync(DateOnly? date, int? cityId) => QueryAsync(date, cityId);

    private Task<ForecastDTO[]> QueryAsync(DateOnly? date = null, int? cityId = null)
    {
        IQueryable<ForecastDTO> query = Context.AsQueryable();

        if (date.HasValue)
            query = query.Where(f => f.Date == date.Value);

        if (cityId.HasValue)
            query = query.Where(f => f.CityId == cityId);

        return Task.FromResult(query.ToArray());
    }

    public async Task<bool> UpdateAsync(Forecast updatedEntity)
    {
        var index = Context.FindIndex(f => f.Id == updatedEntity.Id);

        if (index == -1) return false;

        var source = await FetchAsync(updatedEntity.Id);
        var dto = new ForecastDTO()
            .WithDates(source.CreatedOn, timeProvider.GetLocalNow().Date)
            .WithEntity(updatedEntity);
        Context[index] = dto;

        return true;
    }

    public Task<Forecast[]> RetrieveExternalForecastsAsync(CityDTO[] cities)
    {
        throw new NotImplementedException();
    }
}
