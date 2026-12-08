namespace CurlAndMilanesa.Application.Contracts;

/// <summary>Contiene los filtros, orden y paginación del catálogo.</summary>
public sealed record ProductFilter(string? Rubro = null, string? Category = null, int? MinProteina = null,
                                   int? MaxPrecio = null, string? Query = null, string? SortBy = null, string? Direction = null,
                                   int Page = 1, int PageSize = 50);
