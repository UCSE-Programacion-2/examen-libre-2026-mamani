namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Contiene un token de actualización nuevo y su hash.</summary>
public sealed record NewRefreshToken(string RawToken, string TokenHash);
