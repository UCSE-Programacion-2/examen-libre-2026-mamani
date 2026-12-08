namespace CurlAndMilanesa.Application.Contracts;

/// <summary>Contiene los filtros de búsqueda de pedidos.</summary>
public sealed record OrderFilter(string? Query, string? Status, string? Type);
