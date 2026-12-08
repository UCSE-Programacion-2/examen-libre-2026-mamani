namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Datos de un producto más vendido.</summary>
public sealed record BestsellerResponse(int ProductId, string Name, int Qty);
