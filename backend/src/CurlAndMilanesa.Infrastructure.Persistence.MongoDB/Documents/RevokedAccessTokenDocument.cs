using MongoDB.Bson.Serialization.Attributes;

namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>Access token revocado. El índice TTL la borra al vencer el token.</summary>
internal sealed class RevokedAccessTokenDocument
{
  /// <summary>Identificador del token (claim jti).</summary>
  [BsonId] public string Id { get; set; } = "";

  /// <summary>Vencimiento del access token en UTC; pasado este instante el documento se elimina.</summary>
  public DateTime ExpiresAtUtc { get; set; }
}
