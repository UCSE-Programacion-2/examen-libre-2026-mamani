using System.Security.Cryptography;
using System.Text;
using CurlAndMilanesa.Application.Abstractions;

namespace CurlAndMilanesa.Infrastructure.Security;

/// <summary>Genera tokens de renovación y sus hashes.</summary>
public sealed class RefreshTokenFactory : IRefreshTokenFactory
{
  /// <summary>Genera un token aleatorio y su hash para almacenamiento.</summary>
  public NewRefreshToken Create()
  {
    var raw = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
        .TrimEnd('=').Replace('+', '-').Replace('/', '_');
    return new NewRefreshToken(raw, HashToken(raw));
  }

  /// <summary>Calcula el hash del token recibido.</summary>
  public string HashToken(string rawToken) =>
      Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));
}
