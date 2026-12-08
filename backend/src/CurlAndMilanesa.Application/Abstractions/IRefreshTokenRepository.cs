using CurlAndMilanesa.Domain.Users;

namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Define la persistencia de tokens de actualización.</summary>
public interface IRefreshTokenRepository
{
  /// <summary>Guarda un token de actualización.</summary>
  Task InsertAsync(RefreshToken token, CancellationToken ct);

  /// <summary>Busca un token de actualización por su hash.</summary>
  Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct);

  /// <summary>Actualiza un token de actualización persistido.</summary>
  Task ReplaceAsync(RefreshToken token, CancellationToken ct);
}
