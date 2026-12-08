using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Exceptions;
using CurlAndMilanesa.Domain.Common;
using CurlAndMilanesa.Domain.Products;

namespace CurlAndMilanesa.Application.Services.Catalog;

/// <summary>Lógica de consulta del catálogo público: filtros, orden, paginación y lectura por id.</summary>
public sealed class ProductCatalogService(IProductRepository products)
{
  /// <summary>Lista productos traduciendo los filtros del contrato a una consulta de persistencia.</summary>
  /// <remarks>El tamaño de página se limita a 1..100 en vez de rechazar valores mayores: el frontend puede pedir más y recibir el máximo.</remarks>
  public Task<PagedResult<Product>> ListAsync(ProductFilter filter, CancellationToken ct) =>
                                    products.ListAsync(BuildQuery(filter), ct);


  /// <summary>Devuelve un producto por id o lanza NotFoundException.</summary>
  public async Task<Product> GetByIdAsync(int id, CancellationToken ct) =>
                             await products.GetByIdAsync(id, ct) ?? throw new NotFoundException("Product", id.ToString());


  /// <summary>Convierte el filtro de entrada en una consulta validada. Las claves inválidas lanzan VALIDATION_ERROR.</summary>
  internal static ProductQuery BuildQuery(ProductFilter filter)
  {
    Rubro? rubro = filter.Rubro is null or "" or "Todos" ? null : ProductCatalogKeys.ParseRubro(filter.Rubro);

    ProductCategory? category = filter.Category is null or "" or "Todas" ? null : ProductCatalogKeys.ParseCategory(filter.Category);

    var sort = filter.SortBy switch
    {
      null or "" or "id" => ProductSortField.Id,
      "name" => ProductSortField.Name,
      "price" => ProductSortField.Price,
      "proteinasGramos" => ProductSortField.Proteinas,
      _ => throw new DomainValidationException("VALIDATION_ERROR", "El orden no es válido.")
    };

    var descending = filter.Direction switch
    {
      null or "" or "asc" => false,
      "desc" => true,
      _ => throw new DomainValidationException("VALIDATION_ERROR", "La dirección de orden no es válida.")
    };

    return new ProductQuery(rubro, category, filter.MinProteina > 0 ? filter.MinProteina : null,
        filter.MaxPrecio > 0 ? filter.MaxPrecio : null, filter.Query?.Trim(), sort, descending,
        Math.Max(1, filter.Page), Math.Clamp(filter.PageSize, 1, 100));
  }
}
