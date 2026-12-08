using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Exceptions;
using CurlAndMilanesa.Domain.Products;

namespace CurlAndMilanesa.Application.Services.Catalog;

/// <summary>Alta, modificación y baja de productos para el backoffice.</summary>
public sealed class ProductAdminService(IProductRepository products, ISequenceGenerator sequences)
{

  /// <summary>Crea un producto con id de la secuencia "products" (la primera vez arranca en 13 porque 1-12 son del seed).</summary>
  public async Task<Product> CreateAsync(CreateProductInput input, CancellationToken ct)
  {
    var id = checked((int)await sequences.NextAsync("products", ct));

    var product = Product.Create(id, input.Name, input.Price, input.Category, input.Rubro, input.Description,

        input.Image, input.CaloriasAprox, input.ProteinasGramos, input.PorcionOTipo, input.Stock);
    await products.InsertAsync(product, ct);

    return product;
  }



  /// <summary>Actualiza un producto existente. Lanza NotFoundException si no existe.</summary>
  public async Task<Product> UpdateAsync(int id, UpdateProductInput input, CancellationToken ct)
  {
    var product = await products.GetByIdAsync(id, ct) ?? throw new NotFoundException("Product", id.ToString());

    // Si el cliente no manda imagen, se conserva la actual: la imagen se cambia con el endpoint de subida.
    product.Update(input.Name, input.Price, input.Category, input.Rubro, input.Description, input.Image ?? product.Image,
                  input.CaloriasAprox, input.ProteinasGramos, input.PorcionOTipo, input.Stock);

    await products.ReplaceAsync(product, ct);

    return product;
  }



  /// <summary>Elimina un producto. No revisa pedidos existentes: los pedidos guardan su propio snapshot.</summary>
  public async Task DeleteAsync(int id, CancellationToken ct)
  {
    if (!await products.DeleteAsync(id, ct))
    {
      throw new NotFoundException("Product", id.ToString());
    }
  }
}
