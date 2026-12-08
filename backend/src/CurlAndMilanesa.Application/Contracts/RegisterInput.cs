namespace CurlAndMilanesa.Application.Contracts;

/// <summary>Contiene los datos para registrar una cuenta.</summary>
public sealed record RegisterInput(string Name, string Email, string Password);
