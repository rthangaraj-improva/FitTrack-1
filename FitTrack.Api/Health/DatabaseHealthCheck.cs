using System;
using System.Threading;
using System.Threading.Tasks;
using FitTrack.Data.Context;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace FitTrack.Api.Health;

public class DatabaseHealthCheck : IHealthCheck
{
    private readonly FitTrackDbContext _dbContext;

    public DatabaseHealthCheck(FitTrackDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
            if (canConnect)
            {
                return HealthCheckResult.Healthy("Database is reachable and responding.");
            }
            return HealthCheckResult.Unhealthy("Database connection test returned false.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Database connection failed with an exception.", ex);
        }
    }
}
