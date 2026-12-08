namespace CurlAndMilanesa.Api.Seeding;

/// <summary>
/// Relaciona cada producto del catálogo inicial con su archivo de imagen en la carpeta de assets del frontend
/// (campo <c>image</c> de src/api/data.js en el proyecto frontend).
/// </summary>
public static class CatalogImageFiles
{
  /// <summary>Nombre de archivo por id de producto.</summary>
  public static IReadOnlyDictionary<int, string> FileByProductId { get; } = new Dictionary<int, string>
  {
    [1] = "milanesa-napolitana.jpg",
    [2] = "sandwich-suprema.jpg",
    [3] = "milanesa-caballo-xl.jpg",
    [4] = "papas-horno.jpg",
    [5] = "bowl-pollo-arroz.jpg",
    [6] = "tortilla-avena.jpg",
    [7] = "pechuga-pure-batata.jpg",
    [8] = "ensalada-cesar.jpg",
    [9] = "pase-mensual.jpg",
    [10] = "pase-semanal.jpg",
    [11] = "botella-shaker.jpg",
    [12] = "straps-levantamiento.jpg",
  };
}
