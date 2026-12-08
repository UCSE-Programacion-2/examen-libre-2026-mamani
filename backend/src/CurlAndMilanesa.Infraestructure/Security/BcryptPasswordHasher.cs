using System.Text;
using BCrypt.Net;
using CurlAndMilanesa.Application.Abstractions;

namespace CurlAndMilanesa.Infrastructure.Security;

/// <summary>Protege contraseñas con BCrypt, evitando el truncamiento de claves mayores a 72 bytes.</summary>
public sealed class BcryptPasswordHasher : IPasswordHasher
{
  // Work factor 12: coste recomendado por OWASP para BCrypt (2^12 iteraciones).
  private const int WorkFactor = 12;
  /// <summary>Límite de bytes UTF-8 admitidos por BCrypt.</summary>
  public const int MaxPasswordBytes = 72;

  /// <summary>Genera un hash BCrypt con coste 12.</summary>
  public string Hash(string password)
  {
    EnsureWithinLimit(password);
    return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
  }

  /// <summary>Comprueba la contraseña sin revelar hashes inválidos.</summary>
  public bool Verify(string password, string passwordHash)
  {
    if (Encoding.UTF8.GetByteCount(password) > MaxPasswordBytes)
    {
      return false;
    }
    try
    {
      return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }
    catch (SaltParseException)
    {
      // Un hash mal formado no es una contraseña válida: se trata como incorrecta, sin revelar el motivo.
      return false;
    }
  }

  private static void EnsureWithinLimit(string password)
  {
    if (Encoding.UTF8.GetByteCount(password) > MaxPasswordBytes)
    {
      throw new ArgumentException($"La contraseña no puede superar {MaxPasswordBytes} bytes en UTF-8.", nameof(password));
    }
  }
}
