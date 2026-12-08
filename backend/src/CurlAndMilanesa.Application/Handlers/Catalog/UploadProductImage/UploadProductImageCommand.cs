using CurlAndMilanesa.Domain.Products;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Catalog.UploadProductImage;

/// <summary>
/// Sube la imagen de un producto. <c>Content</c> es el flujo del archivo; <c>Length</c> y <c>ContentType</c> se
/// validan antes de subir nada.
/// </summary>
public sealed record UploadProductImageCommand(int ProductId, Stream Content, string ContentType, long Length) : IRequest<Product>;
