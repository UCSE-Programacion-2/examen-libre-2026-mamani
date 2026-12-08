using AutoMapper;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Domain.Products;

namespace CurlAndMilanesa.Api.Mapping;

/// <summary>
/// Convierte un producto de dominio en su contrato público. AutoMapper hace el mapeo plano; la URL de la imagen
/// se completa aquí porque depende del almacenamiento configurado (Azurite o Azure).
/// </summary>
public sealed class ProductResponseMapper(IMapper mapper, IProductImageStorage images)
{
  /// <summary>Mapea el producto y agrega la URL pública de su imagen.</summary>
  public ProductResponse Map(Product product) =>
      mapper.Map<ProductResponse>(product) with
      {
        ImageUrl = string.IsNullOrEmpty(product.Image) ? string.Empty : images.GetPublicUrl(product.Image),
      };
}
