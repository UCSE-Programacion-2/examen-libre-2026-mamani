using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Exceptions;
using CurlAndMilanesa.Domain.Common;
using CurlAndMilanesa.Domain.Products;

namespace CurlAndMilanesa.Application.Services.Catalog;

/// <summary>Subida de imágenes de producto: valida, sube el blob, guarda la referencia y borra la imagen anterior.</summary>
/// <remarks>
/// El orden importa: primero se sube el blob nuevo, luego se guarda la referencia y, al final, se borra el anterior.
/// Si falla el guardado, queda un blob huérfano (sin referencia) en vez de un producto apuntando a una imagen inexistente.
/// </remarks>
public sealed class ProductImageService(IProductRepository products, IProductImageStorage images)
{
  /// <summary>Tipos MIME aceptados para las imágenes de producto.</summary>
  private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/webp"];

  /// <summary>Tamaño máximo permitido de la imagen: 2 MB.</summary>
  public const long MaxBytes = 2 * 1024 * 1024;

  /// <summary>Valida la imagen, la sube y actualiza la referencia del producto. Devuelve el producto actualizado.</summary>
  public async Task<Product> UploadAsync(int productId, Stream content, string contentType, long length, CancellationToken ct)
  {
    if (!AllowedContentTypes.Contains(contentType))
    {
      throw new DomainValidationException("IMAGE_TYPE_NOT_SUPPORTED", "Formato de imagen no permitido. Usá JPG, PNG o WEBP.");
    }

    if (length <= 0 || length > MaxBytes)
    {
      throw new DomainValidationException("IMAGE_TOO_LARGE", "La imagen debe pesar entre 1 byte y 2 MB.");
    }

    var product = await products.GetByIdAsync(productId, ct)
        ?? throw new NotFoundException("Product", productId.ToString());

    var previousBlob = product.Image;

    var newBlob = await images.UploadAsync(productId, content, contentType, ct);

    product.ChangeImage(newBlob);

    await products.ReplaceAsync(product, ct);

    if (!string.IsNullOrEmpty(previousBlob))
    {
      await images.DeleteAsync(previousBlob, ct);
    }

    return product;
  }
}
