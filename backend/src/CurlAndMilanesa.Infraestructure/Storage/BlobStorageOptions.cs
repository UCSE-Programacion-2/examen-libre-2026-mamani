using System.ComponentModel.DataAnnotations;

namespace CurlAndMilanesa.Infrastructure.Storage;

/// <summary>Opciones de Azure Blob Storage, leídas de la sección "BlobStorage".</summary>
public sealed class BlobStorageOptions
{
  /// <summary>Nombre de la sección de configuración.</summary>
  public const string SectionName = "BlobStorage";


  /// <summary>Cadena de conexión: cuenta de Azure en producción o Azurite en local.</summary>
  [Required]
  public string ConnectionString { get; set; } = string.Empty;


  /// <summary>Contenedor donde se guardan las imágenes de producto. Es público de lectura.</summary>
  [Required]
  public string ContainerName { get; set; } = "product-images";

  /// <summary>
  /// URL base pública que ve el navegador (por ejemplo http://127.0.0.1:10000/devstoreaccount1 con Azurite).
  /// Si no se define, se usa la URI del blob que reporta el SDK.
  /// </summary>
  public string? PublicBaseUrl { get; set; }
}
