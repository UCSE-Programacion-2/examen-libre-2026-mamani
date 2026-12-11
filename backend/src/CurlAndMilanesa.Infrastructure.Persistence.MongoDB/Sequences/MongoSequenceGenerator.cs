using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Sessions;
using MongoDB.Driver;

namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Sequences;

/// <summary>Genera secuencias mediante contadores de MongoDB.</summary>
internal sealed class MongoSequenceGenerator(IMongoDatabase database) : ISequenceGenerator
{
  /// <summary>Obtiene el siguiente valor del contador mediante incremento atómico.</summary>
  public async Task<long> NextAsync(string name, CancellationToken ct)
  {
    var counters = database.GetCollection<CounterDocument>("counters");

    var counter = await counters.FindOneAndUpdateInSessionAsync(counterDocument => counterDocument.Id == name,
        Builders<CounterDocument>.Update.Inc(counterDocument => counterDocument.Value, 1),
        new FindOneAndUpdateOptions<CounterDocument> { ReturnDocument = ReturnDocument.After }, ct);

    return counter?.Value ?? throw new InvalidOperationException($"Counter '{name}' is not initialized.");
  }
}
