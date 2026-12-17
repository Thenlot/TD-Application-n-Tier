namespace Bulleteo.Domain.Contracts;

public interface IRepository<TEntity, TDto>
    where TEntity: AbstractEntity
    where TDto : AbstractDTO<TEntity>
{
    Task<int> PersistAsync(TEntity entity);
    Task<bool> UpdateAsync(TEntity updatedEntity);
    
    Task<TDto> FetchAsync(int id);
    Task<TDto[]> SelectAsync(DateOnly? date);
}
