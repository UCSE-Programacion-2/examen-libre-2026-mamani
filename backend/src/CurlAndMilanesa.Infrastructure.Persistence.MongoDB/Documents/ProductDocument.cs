using CurlAndMilanesa.Domain.Products;
using MongoDB.Bson.Serialization.Attributes;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>Representa un producto guardado en la colección products.</summary>
internal sealed class ProductDocument : AuditableDocument
{
  /// <summary>Identifica el producto con el número utilizado por el frontend.</summary>
  [BsonId] public int Id { get; set; }

  /// <summary>Contiene el nombre mostrado en el catálogo.</summary>
  public string Name { get; set; } = "";

  /// <summary>Indica el precio en pesos argentinos.</summary>
  public int Price { get; set; }

  /// <summary>Indica la categoría del catálogo.</summary>
  public ProductCategory Category { get; set; }

  /// <summary>Indica si el producto pertenece a rotisería o gimnasio.</summary>
  public Rubro Rubro { get; set; }

  /// <summary>Contiene la descripción visible del producto.</summary>
  public string Description { get; set; } = "";

  /// <summary>Contiene la referencia a la imagen del producto.</summary>
  public string Image { get; set; } = "";

  /// <summary>Indica las calorías aproximadas por porción.</summary>
  public int CaloriasAprox { get; set; }

  /// <summary>Indica los gramos de proteínas por porción.</summary>
  public int ProteinasGramos { get; set; }

  /// <summary>Describe la porción o el tipo del producto.</summary>
  public string PorcionOTipo { get; set; } = "";

  /// <summary>Indica las unidades disponibles para comprar.</summary>
  public int Stock { get; set; }
}
