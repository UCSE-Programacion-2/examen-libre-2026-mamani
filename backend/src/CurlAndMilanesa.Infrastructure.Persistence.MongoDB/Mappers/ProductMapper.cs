using CurlAndMilanesa.Domain.Products;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Mappers;

/// <summary>Convierte productos entre dominio y persistencia.</summary>
internal static class ProductMapper
{
  /// <summary>Rehidrata y valida un producto desde su documento.</summary>
  public static Product ToDomain(ProductDocument productDocument) => Product.Create(productDocument.Id, productDocument.Name, productDocument.Price,
                                                                                    productDocument.Category, productDocument.Rubro, productDocument.Description,
                                                                                    productDocument.Image, productDocument.CaloriasAprox, productDocument.ProteinasGramos,
                                                                                    productDocument.PorcionOTipo, productDocument.Stock);
  /// <summary>Convierte un producto en documento persistible.</summary>
  public static ProductDocument ToDocument(Product product) => new()
  {
    Id = product.Id,
    Name = product.Name,
    Price = product.Price,
    Category = product.Category,
    Rubro = product.Rubro,
    Description = product.Description,
    Image = product.Image,
    CaloriasAprox = product.CaloriasAprox,
    ProteinasGramos = product.ProteinasGramos,
    PorcionOTipo = product.PorcionOTipo,
    Stock = product.Stock
  };
}
