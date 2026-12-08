namespace CurlAndMilanesa.Infrastructure.Security;

/// <summary>Contiene la configuración de firma y destinatarios JWT.</summary>
public sealed class JwtOptions
{
  /// <summary>Identifica al emisor aceptado de los tokens de acceso.</summary>
  public string Issuer { get; set; } = string.Empty;

  /// <summary>Identifica al destinatario aceptado de los tokens de acceso.</summary>
  public string Audience { get; set; } = string.Empty;

  /// <summary>Contiene la clave utilizada para firmar los tokens de acceso.</summary>
  public string SigningKey { get; set; } = string.Empty;
}
