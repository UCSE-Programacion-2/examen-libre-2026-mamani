using Microsoft.AspNetCore.Http;

namespace CurlAndMilanesa.Api.Auth;

/// <summary>
/// Cookie del refresh token. Va en HttpOnly para que JavaScript no pueda leerla (protege frente a XSS).
/// Path /api/auth: el navegador solo la envía a login, refresh y logout.
/// SameSite es configurable (Auth:RefreshCookieSameSite). Lax sirve cuando frontend y API comparten sitio (localhost);
/// None es obligatorio si cambian de dominio, y exige Secure (HTTPS).
/// </summary>
public static class RefreshCookie
{
  /// <summary>Nombre de la cookie.</summary>
  public const string Name = "cm_refresh";

  /// <summary>Opciones para crear la cookie con su vencimiento.</summary>
  /// <param name="expiresAtUtc">Vencimiento del refresh token.</param>
  /// <param name="secure">True fuera de desarrollo (HTTPS). Se fuerza a true con SameSite=None.</param>
  /// <param name="sameSite">Política SameSite (default Lax).</param>
  public static CookieOptions Options(DateTimeOffset expiresAtUtc, bool secure, SameSiteMode sameSite = SameSiteMode.Lax) => new()
  {
    HttpOnly = true,
    Secure = secure || sameSite == SameSiteMode.None,
    SameSite = sameSite,
    Path = "/api/auth",
    Expires = expiresAtUtc,
  };

  /// <summary>Interpreta el valor de configuración. Vacío usa Lax; un valor desconocido falla al arrancar.</summary>
  public static SameSiteMode ParseSameSite(string? configured) => string.IsNullOrWhiteSpace(configured)
      ? SameSiteMode.Lax
      : Enum.TryParse<SameSiteMode>(configured, ignoreCase: true, out var mode) && mode != SameSiteMode.Unspecified
          ? mode
          : throw new InvalidOperationException($"Auth:RefreshCookieSameSite no es válido: '{configured}'. Valores: Lax, Strict, None.");
}
