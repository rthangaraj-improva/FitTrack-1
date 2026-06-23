using Confluent.Kafka;
using System;
using System.Text.Json;
using System.Threading.Tasks;
using FitTrack.Core.Events;
using FitTrack.Core.Interfaces;

namespace FitTrack.Messaging;

public class KafkaDomainEventPublisher : IDomainEventPublisher
{
    private readonly IProducer<string, string> _producer;

    public KafkaDomainEventPublisher()
    {
        var config = new ProducerConfig
        {
            BootstrapServers = "localhost:9092"
        };

        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublishAsync(IDomainEvent domainEvent)
    {
        var json = JsonSerializer.Serialize(domainEvent, domainEvent.GetType());

        await _producer.ProduceAsync(
            "fittrack.booking-events",
            new Message<string, string>
            {
                Key = Guid.NewGuid().ToString(),
                Value = json
            });
    }
}
