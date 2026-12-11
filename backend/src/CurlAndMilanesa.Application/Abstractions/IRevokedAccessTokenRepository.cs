namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Lista de access tokens revocados (logout). Cada entrada vence con su token, así la lista no crece sin límite.</summary>
public interface IRevokedAccessTokenRepository
{
  /// <summary>Marca un access token como revocado hasta su vencimiento. Revocar dos veces no falla.</summary>
  Task RevokeAsync(string tokenId, DateTimeOffset expiresAtUtc, CancellationToken ct);

  /// <summary>Indica si el access token (identificado por su jti) fue revocado.</summary>
  Task<bool> IsRevokedAsync(string tokenId, CancellationToken ct);
}
