using System;
using System.Threading;
using System.Threading.Tasks;
using Confluent.Kafka;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace FitTrack.Api.Health;

public class KafkaHealthCheck : IHealthCheck
{
    private readonly string _bootstrapServers;

    public KafkaHealthCheck()
    {
        // In a real application, this would come from configuration.
        // We match the hardcoded value in KafkaDomainEventPublisher.
        _bootstrapServers = "localhost:9092";
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var config = new AdminClientConfig
            {
                BootstrapServers = _bootstrapServers,
                // Short timeout for health checks so they fail fast if Kafka is down
                SocketTimeoutMs = 2000
            };

            using var adminClient = new AdminClientBuilder(config).Build();
            
            // Fetch metadata to verify connection
            var metadata = adminClient.GetMetadata(TimeSpan.FromSeconds(2));
            
            if (metadata != null && metadata.Brokers.Count > 0)
            {
                return Task.FromResult(HealthCheckResult.Healthy($"Kafka is healthy. Connected to broker(s). count: {metadata.Brokers.Count}"));
            }

            return Task.FromResult(HealthCheckResult.Unhealthy("Kafka returned empty metadata or no brokers found."));
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("Kafka connection failed.", ex));
        }
    }
}
