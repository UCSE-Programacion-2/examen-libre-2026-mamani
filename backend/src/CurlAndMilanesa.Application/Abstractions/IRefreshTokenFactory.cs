namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Define la generación y el cálculo de hashes de tokens de actualización.</summary>
public interface IRefreshTokenFactory
{
  /// <summary>Genera un token de actualización y su hash.</summary>
  NewRefreshToken Create();

  /// <summary>Calcula el hash de un token de actualización.</summary>
  string HashToken(string rawToken);
}
