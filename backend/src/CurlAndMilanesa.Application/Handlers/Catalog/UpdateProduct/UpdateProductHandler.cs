using CurlAndMilanesa.Application.Services.Catalog;
using CurlAndMilanesa.Domain.Products;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Catalog.UpdateProduct;

/// <summary>Mediador de MediatR para el caso de uso UpdateProductCommand. Delega la lógica en el servicio de aplicación.</summary>
public sealed class UpdateProductHandler(ProductAdminService admin) : IRequestHandler<UpdateProductCommand, Product>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<Product> Handle(UpdateProductCommand request, CancellationToken ct)
  {
    return await admin.UpdateAsync(request.Id, request.Input, ct);
  }
}
