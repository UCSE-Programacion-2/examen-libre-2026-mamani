namespace CurlAndMilanesa.Application.Exceptions
{
  /// <summary>Indica que las credenciales de acceso no son válidas.</summary>
  public sealed class InvalidCredentialsException()
                      : ApplicationException("INVALID_CREDENTIALS", "Correo o contraseña incorrectos.");

}
