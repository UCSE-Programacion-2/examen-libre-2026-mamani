namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Define el cálculo y la verificación de hashes de contraseña.</summary>
public interface IPasswordHasher
{
  /// <summary>Calcula el hash de una contraseña.</summary>
  string Hash(string password);

  /// <summary>Comprueba una contraseña frente a su hash.</summary>
  bool Verify(string password, string hash);
}
