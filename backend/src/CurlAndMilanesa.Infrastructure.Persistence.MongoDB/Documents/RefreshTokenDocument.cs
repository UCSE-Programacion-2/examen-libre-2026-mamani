using MongoDB.Bson.Serialization.Attributes;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>Token de renovación almacenado en la colección refresh_tokens.</summary>
internal sealed class RefreshTokenDocument : AuditableDocument
{
  /// <summary>Hash del token, sin su valor original.</summary>
  /// <summary>Identificador basado en el hash del token.</summary>
  [BsonId] public string Id { get; set; } = "";

  public string TokenHash { get; set; } = "";

  /// <summary>Identificador del usuario propietario.</summary>
  public string UserId { get; set; } = "";

  /// <summary>Fecha de vencimiento en UTC.</summary>
  public DateTime ExpiresAtUtc { get; set; }

  /// <summary>Fecha de revocación en UTC, si existe.</summary>
  public DateTime? RevokedAtUtc { get; set; }
}
