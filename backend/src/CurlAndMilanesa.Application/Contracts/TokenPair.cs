namespace CurlAndMilanesa.Application.Contracts;

/// <summary>Contiene los tokens de acceso y actualización con sus vencimientos.</summary>
public sealed record TokenPair(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc,
                               string RefreshToken, DateTimeOffset RefreshTokenExpiresAtUtc);
