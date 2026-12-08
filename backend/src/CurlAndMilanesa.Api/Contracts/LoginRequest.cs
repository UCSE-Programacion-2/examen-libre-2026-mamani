namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Credenciales de ingreso.</summary>
public sealed record LoginRequest(string Email, string Password);
