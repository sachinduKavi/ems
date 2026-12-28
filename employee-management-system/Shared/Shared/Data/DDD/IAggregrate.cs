namespace Shared.Data.DDD;


public interface IAggregrate<T> : IAggregrate, IEntity<T>
{
    
}

public interface IAggregrate: IEntity
{
    IReadOnlyList<IDomainEvent> DomainEvents { get; }
    IDomainEvent[] ClearDomainEvents();
}
