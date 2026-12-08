namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Token para renovar la sesión.</summary>
public sealed record RefreshRequest(string RefreshToken);
