using CurlAndMilanesa.Domain.Products;

namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Reúne filtros, orden y paginación para consultar productos.</summary>
public sealed record ProductQuery(Rubro? Rubro, ProductCategory? Category, int? MinProteina, int? MaxPrecio,
                                  string? Text, ProductSortField SortBy, bool Descending, int Page, int PageSize);
