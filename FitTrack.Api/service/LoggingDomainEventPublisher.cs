using FitTrack.Core.Events;
using FitTrack.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace FitTrack.Api.Service;

public class LoggingDomainEventPublisher : IDomainEventPublisher
{
    private readonly ILogger<LoggingDomainEventPublisher> _logger;

    public LoggingDomainEventPublisher(ILogger<LoggingDomainEventPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync(IDomainEvent domainEvent)
    {
        _logger.LogInformation("Domain Event Fired: {EventName} - {@EventData}", 
            domainEvent.GetType().Name, domainEvent);
        return Task.CompletedTask;
    }
}
