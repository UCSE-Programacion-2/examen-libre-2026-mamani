namespace CurlAndMilanesa.Application.Contracts;

/// <summary>Contiene las credenciales para ingresar.</summary>
public sealed record LoginInput(string Email, string Password);
