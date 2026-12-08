using CurlAndMilanesa.Domain.Common;

namespace CurlAndMilanesa.Domain.Products;

/// <summary>Representa un producto del catálogo y sus existencias.</summary>
public sealed class Product
{
  private Product(int id) => Id = id;

  /// <summary>Obtiene el identificador.</summary>
  public int Id { get; }
  /// <summary>Obtiene el nombre.</summary>
  public string Name { get; private set; } = string.Empty;
  /// <summary>Obtiene el precio en pesos enteros.</summary>
  public int Price { get; private set; }
  /// <summary>Obtiene la categoría del producto.</summary>
  public ProductCategory Category { get; private set; }
  /// <summary>Obtiene el rubro del producto.</summary>
  public Rubro Rubro { get; private set; }
  /// <summary>Obtiene la descripción del producto.</summary>
  public string Description { get; private set; } = string.Empty;
  /// <summary>Obtiene la referencia a la imagen del producto.</summary>
  public string Image { get; private set; } = string.Empty;
  /// <summary>Obtiene las calorías aproximadas.</summary>
  public int CaloriasAprox { get; private set; }
  /// <summary>Obtiene los gramos de proteína.</summary>
  public int ProteinasGramos { get; private set; }
  /// <summary>Obtiene la porción o el tipo del producto.</summary>
  public string PorcionOTipo { get; private set; } = string.Empty;
  /// <summary>Obtiene las unidades disponibles.</summary>
  public int Stock { get; private set; }

  /// <summary>Crea un producto validando sus datos.</summary>
  public static Product Create(int id, string name, int price, ProductCategory category, Rubro rubro,
      string description, string image, int caloriasAprox, int proteinasGramos, string porcionOTipo, int stock)
  {
    var product = new Product(id);
    product.Update(name, price, category, rubro, description, image, caloriasAprox, proteinasGramos, porcionOTipo, stock);
    return product;
  }

  /// <summary>Cambia la referencia a la imagen (nombre del blob). No valida el contenido: eso lo hace la subida.</summary>
  public void ChangeImage(string blobName)
  {
    if (string.IsNullOrWhiteSpace(blobName))
    {
      throw new DomainValidationException("IMAGE_INVALID", "La referencia de imagen no puede estar vacía.");
    }
    Image = blobName;
  }

  /// <summary>Actualiza los datos del producto y valida sus valores.</summary>
  public void Update(string name, int price, ProductCategory category, Rubro rubro,
                     string description, string image, int caloriasAprox, int proteinasGramos, string porcionOTipo, int stock)
  {
    var normalizedName = PersonName.Normalize(name);
    if (price <= 0)
    {
      throw new DomainValidationException("PRICE_INVALID", "El precio debe ser mayor a cero.");
    }
    if (stock < 0)
    {
      throw new DomainValidationException("STOCK_INVALID", "El stock debe ser un número entero, mayor o igual a cero.");
    }
    Name = normalizedName;
    Price = price;
    Category = category;
    Rubro = rubro;
    Description = description;
    Image = image;
    CaloriasAprox = caloriasAprox;
    ProteinasGramos = proteinasGramos;
    PorcionOTipo = porcionOTipo;
    Stock = stock;
  }
}
