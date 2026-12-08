namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Datos de sesión y tokens.</summary>
public sealed record AuthResponse(MeResponse User, string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc,
                                  string RefreshToken, DateTimeOffset RefreshTokenExpiresAtUtc);
