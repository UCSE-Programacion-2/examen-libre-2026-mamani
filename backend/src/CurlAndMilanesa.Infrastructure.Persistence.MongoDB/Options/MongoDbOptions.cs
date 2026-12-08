using System.ComponentModel.DataAnnotations;

namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Options;

/// <summary>Contiene la conexión y base de datos MongoDB.</summary>
public sealed class MongoDbOptions
{
  /// <summary>Nombre de la sección MongoDb de configuración.</summary>
  public const string SectionName = "MongoDb";


  /// <summary>Cadena de conexión al servidor MongoDB.</summary>
  [Required]
  [MinLength(1)]
  public string ConnectionString { get; set; } = string.Empty;


  /// <summary>Nombre de la base de datos utilizada.</summary>
  [Required]
  public string DatabaseName { get; set; } = string.Empty;
}
