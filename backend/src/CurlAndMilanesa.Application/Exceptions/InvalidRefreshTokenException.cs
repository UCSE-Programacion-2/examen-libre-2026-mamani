namespace CurlAndMilanesa.Application.Exceptions
{
  /// <summary>Indica que el token de actualización no es válido.</summary>
  public sealed class InvalidRefreshTokenException()
                     : ApplicationException("INVALID_REFRESH_TOKEN", "El token de actualización no es válido.");

}
