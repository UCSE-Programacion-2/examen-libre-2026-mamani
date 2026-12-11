namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Respuesta de GET /api/health. El token identifica la instancia del proyecto.</summary>
public sealed record HealthResponse(string Status, string Service, string Token);
