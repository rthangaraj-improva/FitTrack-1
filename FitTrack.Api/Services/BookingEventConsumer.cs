using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace FitTrack.Api.Services;

public class BookingEventConsumer : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken token)
    {
        await Task.Yield(); // Prevents blocking startup during blocking Kafka Consume calls

        var config = new ConsumerConfig
        {
            BootstrapServers = "localhost:9092",
            GroupId = "fittrack-consumer-group",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe("fittrack.booking-events");

        try
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var result = consumer.Consume(token);
                    Console.WriteLine($"Received: {result.Message.Value}");
                }
                catch (ConsumeException ex) when (ex.Error.Code == ErrorCode.UnknownTopicOrPart)
                {
                    Console.WriteLine("Kafka topic 'fittrack.booking-events' not found yet. Waiting for topic to be created...");
                    await Task.Delay(3000, token);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Graceful cancellation exit
        }
        finally
        {
            consumer.Close();
        }
    }
}
