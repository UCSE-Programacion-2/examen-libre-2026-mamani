using CurlAndMilanesa.Domain.Users;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Mappers;

/// <summary>Convierte tokens de renovación entre dominio y persistencia.</summary>
internal static class RefreshTokenMapper
{
  /// <summary>Rehidrata un token de renovación desde su documento.</summary>
  public static RefreshToken ToDomain(RefreshTokenDocument refreshTokenDocument) => RefreshToken.Restore(refreshTokenDocument.TokenHash, refreshTokenDocument.UserId,
                                                                                             new DateTimeOffset(refreshTokenDocument.ExpiresAtUtc, TimeSpan.Zero),
                                                                                               refreshTokenDocument.RevokedAtUtc is { } date ? new DateTimeOffset(date, TimeSpan.Zero) : null);

  /// <summary>Convierte un token de renovación en documento persistible.</summary>
  public static RefreshTokenDocument ToDocument(RefreshToken refreshToken) => new()
  {
    Id = refreshToken.TokenHash,
    TokenHash = refreshToken.TokenHash,
    UserId = refreshToken.UserId,
    ExpiresAtUtc = refreshToken.ExpiresAtUtc.UtcDateTime,
    RevokedAtUtc = refreshToken.RevokedAtUtc?.UtcDateTime
  };
}
