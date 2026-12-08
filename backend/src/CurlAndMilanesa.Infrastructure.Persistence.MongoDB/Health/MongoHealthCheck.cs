using Microsoft.Extensions.Diagnostics.HealthChecks;
using MongoDB.Bson;
using MongoDB.Driver;

namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Health;

/// <summary>Comprueba la disponibilidad del servidor MongoDB.</summary>
internal sealed class MongoHealthCheck(IMongoClient client) : IHealthCheck
{
  /// <summary>Comprueba la disponibilidad de MongoDB con un plazo limitado.</summary>
  public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
  {
    using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

    timeout.CancelAfter(TimeSpan.FromSeconds(2));

    try
    {
      await client.GetDatabase("admin").RunCommandAsync<BsonDocument>(
          new BsonDocument("ping", 1), cancellationToken: timeout.Token);

      return HealthCheckResult.Healthy("MongoDB is available.");

    }

    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
    {

      throw;
    }

    catch (Exception)
    {

      return HealthCheckResult.Unhealthy("MongoDB is unavailable.");
    }
  }
}
