using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Sessions;
using MongoDB.Driver;

namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Repositories;

/// <summary>Persiste la lista de access tokens revocados en MongoDB.</summary>
internal sealed class RevokedAccessTokenRepository(IMongoDatabase db) : IRevokedAccessTokenRepository
{
  private const int DuplicateKeyError = 11000;
  private readonly IMongoCollection<RevokedAccessTokenDocument> collection = db.GetCollection<RevokedAccessTokenDocument>("revoked_access_tokens");

  /// <summary>Inserta la revocación. Si ya estaba revocado (clave duplicada), no hace nada.</summary>
  public async Task RevokeAsync(string tokenId, DateTimeOffset expiresAtUtc, CancellationToken ct)
  {
    try
    {
      await collection.InsertOneInSessionAsync(new RevokedAccessTokenDocument { Id = tokenId, ExpiresAtUtc = expiresAtUtc.UtcDateTime }, ct);
    }
    catch (MongoWriteException e) when (e.WriteError.Code == DuplicateKeyError)
    {
      // Ya estaba revocado: el resultado es el mismo.
    }
  }

  /// <summary>Busca el jti en la lista de revocados.</summary>
  public async Task<bool> IsRevokedAsync(string tokenId, CancellationToken ct) =>
      await collection.CountDocumentsInSessionAsync(Builders<RevokedAccessTokenDocument>.Filter.Eq(document => document.Id, tokenId), ct) > 0;
}
