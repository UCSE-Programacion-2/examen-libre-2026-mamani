namespace CurlAndMilanesa.Application.Common
{

  /// <summary>Establece la duración de los tokens de autenticación.</summary>
  public sealed record AuthPolicy(TimeSpan RefreshTokenLifetime, TimeSpan AccessTokenLifetime);
}
