namespace Bulleteo.Domain.Contracts;

public abstract class AbstractDTO<TEntity>() where TEntity : AbstractEntity
{
    public int Id { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime LastUpdatedOn { get; set; }

    public virtual AbstractDTO<TEntity> WithEntity(TEntity entity)
    {
        Id = entity.Id;
        return this;
    }

    public virtual AbstractDTO<TEntity> WithDates(DateTime createdOn, DateTime lastUpdatedOn)
    {
        CreatedOn = createdOn;
        LastUpdatedOn = lastUpdatedOn;
        return this;
    }
}
