using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Domain.Users;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Mappers;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Sessions;
using MongoDB.Driver;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Repositories;

/// <summary>Persiste y consulta tokens de renovación en MongoDB.</summary>
internal sealed class RefreshTokenRepository(IMongoDatabase db) : MongoRepository<RefreshTokenDocument>(db.GetCollection<RefreshTokenDocument>("refresh_tokens")), IRefreshTokenRepository
{
  /// <summary>Busca un token de renovación por su hash.</summary>
  public async Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct) { var refreshTokenDocument = await Collection.FindInSession(tokenDocument => tokenDocument.TokenHash == tokenHash).FirstOrDefaultAsync(ct); return refreshTokenDocument is null ? null : RefreshTokenMapper.ToDomain(refreshTokenDocument); }

  /// <summary>Guarda un token de renovación nuevo.</summary>
  public Task InsertAsync(RefreshToken token, CancellationToken ct) => base.InsertAsync(RefreshTokenMapper.ToDocument(token), ct);

  /// <summary>Actualiza un token de renovación.</summary>
  public Task ReplaceAsync(RefreshToken token, CancellationToken ct) => base.ReplaceAsync(token.TokenHash, RefreshTokenMapper.ToDocument(token), ct);
}
