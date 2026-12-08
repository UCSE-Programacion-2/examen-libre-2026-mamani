using CurlAndMilanesa.Application.Services.Catalog;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Catalog.DeleteProduct;

/// <summary>Mediador de MediatR para el caso de uso DeleteProductCommand. Delega la lógica en el servicio de aplicación.</summary>
public sealed class DeleteProductHandler(ProductAdminService admin) : IRequestHandler<DeleteProductCommand, Unit>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken ct)
  {
    await admin.DeleteAsync(request.Id, ct);
    return Unit.Value;
  }
}
