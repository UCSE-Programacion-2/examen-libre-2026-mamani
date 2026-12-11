using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Application.Services.Catalog;
using CurlAndMilanesa.Domain.Products;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Catalog.ListProducts;

/// <summary>Mediador de MediatR para el caso de uso ListProductsQuery. Delega la lógica en el servicio de aplicación.</summary>
public sealed class ListProductsHandler(ProductCatalogService catalog) : IRequestHandler<ListProductsQuery, PagedResult<Product>>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<PagedResult<Product>> Handle(ListProductsQuery request, CancellationToken ct)
  {
    return await catalog.ListAsync(request.Filter, ct);
  }
}
