namespace CurlAndMilanesa.Domain.Users;

/// <summary>Representa un token de actualización mediante su hash y vigencia.</summary>
public sealed class RefreshToken(string tokenHash, string userId, DateTimeOffset expiresAtUtc)
{
  /// <summary>Obtiene el hash del token de actualización.</summary>
  public string TokenHash { get; } = tokenHash;

  /// <summary>Obtiene el identificador de la cuenta asociada, si existe.</summary>
  public string UserId { get; } = userId;

  /// <summary>Obtiene el vencimiento en UTC.</summary>
  public DateTimeOffset ExpiresAtUtc { get; } = expiresAtUtc;

  /// <summary>Obtiene la fecha de revocación en UTC, si existe.</summary>
  public DateTimeOffset? RevokedAtUtc { get; private set; }



  /// <summary>Reconstruye un token persistido con su estado de revocación.</summary>
  public static RefreshToken Restore(string tokenHash, string userId, DateTimeOffset expiresAtUtc, DateTimeOffset? revokedAtUtc)
  {
    var token = new RefreshToken(tokenHash, userId, expiresAtUtc);
    if (revokedAtUtc is { } revokedAt)
    {
      token.Revoke(revokedAt);
    }
    return token;
  }

  /// <summary>Registra la revocación si aún no se revocó.</summary>
  public void Revoke(DateTimeOffset now) => RevokedAtUtc ??= now;


  /// <summary>Comprueba si el token sigue vigente y no fue revocado.</summary>
  public bool IsActive(DateTimeOffset now) => RevokedAtUtc is null && now < ExpiresAtUtc;
}
