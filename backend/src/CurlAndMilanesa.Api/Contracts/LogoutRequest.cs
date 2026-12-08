namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Token de la sesión que se cierra.</summary>
public sealed record LogoutRequest(string RefreshToken);
