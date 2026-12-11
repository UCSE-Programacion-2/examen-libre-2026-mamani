using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Sessions;
using MongoDB.Driver;

namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB;

/// <summary>Unidad de trabajo sobre transacciones de MongoDB (requiere replica set).</summary>
internal sealed class MongoUnitOfWork(IMongoClient client) : IUnitOfWork
{
  /// <summary>Ejecuta el trabajo en una transacción; MongoDB reintenta los errores transitorios de escritura.</summary>
  public async Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken ct)
  {
    using var session = await client.StartSessionAsync(cancellationToken: ct);
    return await session.WithTransactionAsync(async (handle, token) =>
    {
      MongoSessionContext.Current = handle;
      try
      {
        return await work(token);
      }
      finally
      {
        MongoSessionContext.Current = null;
      }
    }, cancellationToken: ct);
  }
}
