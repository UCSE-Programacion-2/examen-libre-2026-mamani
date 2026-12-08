using CurlAndMilanesa.Domain.Common;

namespace CurlAndMilanesa.Domain.Products;

/// <summary>Convierte categorías y rubros a claves externas y viceversa.</summary>
public static class ProductCatalogKeys
{
  /// <summary>Obtiene la clave externa de una categoría.</summary>
  public static string CategoryKey(ProductCategory category) => category switch
  {
    ProductCategory.MinutasRotiseria => "minutas-rotiseria",
    ProductCategory.ViandasFitness => "viandas-fitness",
    ProductCategory.GimnasioPases => "gimnasio-pases",
    _ => throw new DomainValidationException("VALIDATION_ERROR", "La categoría no es válida.")
  };

  /// <summary>Obtiene la clave externa de un rubro.</summary>
  public static string RubroKey(Rubro rubro) => rubro switch
  {
    Rubro.Rotiseria => "rotiseria",
    Rubro.Gimnasio => "gimnasio",
    _ => throw new DomainValidationException("VALIDATION_ERROR", "El rubro no es válido.")
  };

  /// <summary>Interpreta una clave externa como categoría.</summary>
  public static ProductCategory ParseCategory(string category) => category switch
  {
    "minutas-rotiseria" => ProductCategory.MinutasRotiseria,
    "viandas-fitness" => ProductCategory.ViandasFitness,
    "gimnasio-pases" => ProductCategory.GimnasioPases,
    _ => throw new DomainValidationException("VALIDATION_ERROR", "La categoría no es válida.")
  };

  /// <summary>Interpreta una clave externa como rubro.</summary>
  public static Rubro ParseRubro(string rubro) => rubro switch
  {
    "rotiseria" => Rubro.Rotiseria,
    "gimnasio" => Rubro.Gimnasio,
    _ => throw new DomainValidationException("VALIDATION_ERROR", "El rubro no es válido.")
  };
}
