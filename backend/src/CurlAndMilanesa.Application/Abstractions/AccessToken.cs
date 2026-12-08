namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Contiene un token de acceso y su vencimiento.</summary>
public sealed record AccessToken(string Token, DateTimeOffset ExpiresAtUtc);
