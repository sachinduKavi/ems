using MediatR;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Shared.Data.DDD;

namespace Shared.Data.Interceptors;

public class DomainEventsInterceptor(IPublisher publisher) : SaveChangesInterceptor
{
    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
        {
            var domainEvents = eventData.Context.ChangeTracker
                .Entries<IAggregrate>()
                .SelectMany(entry => entry.Entity.ClearDomainEvents())
                .ToList();

            foreach (var domainEvent in domainEvents)
                await publisher.Publish(domainEvent, cancellationToken);
        }

        return await base.SavedChangesAsync(eventData, result, cancellationToken);
    }
}
