using CurlAndMilanesa.Application.Services.Catalog;
using CurlAndMilanesa.Domain.Products;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Catalog.CreateProduct;

/// <summary>Mediador de MediatR para el caso de uso CreateProductCommand. Delega la lógica en el servicio de aplicación.</summary>
public sealed class CreateProductHandler(ProductAdminService admin) : IRequestHandler<CreateProductCommand, Product>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<Product> Handle(CreateProductCommand request, CancellationToken ct)
  {
    return await admin.CreateAsync(request.Input, ct);
  }
}
