namespace Bulleteo.Domain.Contracts;

public abstract class AbstractEntity(int id)
{
    public int Id { get; } = id;
}
