namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Datos de sesión. El refresh token viaja en cookie HttpOnly, no en el cuerpo.</summary>
public sealed record AuthResponse(MeResponse User, string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc);
