namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Datos públicos de la cuenta.</summary>
public sealed record MeResponse(string Id, string Name, string Email, string Role);
