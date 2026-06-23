using FitTrack.Core.Events;

namespace FitTrack.Core.Interfaces;

public interface IDomainEventPublisher
{
    Task PublishAsync(IDomainEvent domainEvent);
}