namespace Shared.Messaging.Events;

public record IntegrationEvents
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccuredOn => DateTime.Now;
    public string EventType => GetType().AssemblyQualifiedName;
}