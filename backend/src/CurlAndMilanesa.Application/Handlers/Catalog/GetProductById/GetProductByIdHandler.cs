using CurlAndMilanesa.Application.Services.Catalog;
using CurlAndMilanesa.Domain.Products;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Catalog.GetProductById;

/// <summary>Mediador de MediatR para el caso de uso GetProductByIdQuery. Delega la lógica en el servicio de aplicación.</summary>
public sealed class GetProductByIdHandler(ProductCatalogService catalog) : IRequestHandler<GetProductByIdQuery, Product>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<Product> Handle(GetProductByIdQuery request, CancellationToken ct)
  {
    return await catalog.GetByIdAsync(request.Id, ct);
  }
}
