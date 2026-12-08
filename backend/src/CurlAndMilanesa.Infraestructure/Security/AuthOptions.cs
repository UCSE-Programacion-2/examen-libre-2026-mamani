using System.ComponentModel.DataAnnotations;

namespace CurlAndMilanesa.Infrastructure.Security;

/// <summary>Configura la duración de los tokens de autenticación.</summary>
public sealed record AuthOptions
{
  /// <summary>Nombre de la sección Auth de configuración.</summary>
  public const string SectionName = "Auth";

  /// <summary>Vigencia en días de los tokens de renovación.</summary>
  [Range(1, int.MaxValue)]
  public int RefreshTokenDays { get; set; }

  /// <summary>Vigencia en minutos de los tokens de acceso.</summary>
  [Range(1, int.MaxValue)]
  public int AccessTokenMinutes { get; set; } = 15;
}
