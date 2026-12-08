using CurlAndMilanesa.Application.Services.Catalog;
using CurlAndMilanesa.Domain.Products;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Catalog.UploadProductImage;

/// <summary>Mediador de MediatR para el caso de uso UploadProductImageCommand. Delega la lógica en el servicio de aplicación.</summary>
public sealed class UploadProductImageHandler(ProductImageService images) : IRequestHandler<UploadProductImageCommand, Product>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<Product> Handle(UploadProductImageCommand request, CancellationToken ct)
  {
    return await images.UploadAsync(request.ProductId, request.Content, request.ContentType, request.Length, ct);
  }
}
