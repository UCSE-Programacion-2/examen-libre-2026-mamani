namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Datos necesarios para registrar una cuenta.</summary>
public sealed record RegisterRequest(string Name, string Email, string Password);
