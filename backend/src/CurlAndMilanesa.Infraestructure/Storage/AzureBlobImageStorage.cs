using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using CurlAndMilanesa.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace CurlAndMilanesa.Infrastructure.Storage;

/// <summary>Guarda las imágenes de producto en un contenedor de Azure Blob Storage.</summary>
public sealed class AzureBlobImageStorage(IOptions<BlobStorageOptions> options) : IProductImageStorage
{
  private readonly BlobStorageOptions _options = options.Value;
  private readonly BlobContainerClient _container = new(options.Value.ConnectionString, options.Value.ContainerName);


  /// <summary>Sube la imagen con un nombre único por producto para que el caché del navegador no reuse versiones viejas.</summary>
  public async Task<string> UploadAsync(int productId, Stream content, string contentType, CancellationToken ct)
  {
    var blobName = $"products/{productId}/{Guid.NewGuid():N}{ExtensionFor(contentType)}";
    await _container.GetBlobClient(blobName).UploadAsync(content, new BlobHttpHeaders { ContentType = contentType }, cancellationToken: ct);
    return blobName;
  }


  /// <summary>Borra el blob si existe; ausente no es error.</summary>
  public async Task DeleteAsync(string blobName, CancellationToken ct) =>
      await _container.GetBlobClient(blobName).DeleteIfExistsAsync(cancellationToken: ct);


  /// <summary>Arma la URL pública usando la base configurada o la URI real del blob.</summary>
  public string GetPublicUrl(string blobName)
  {
    if (!string.IsNullOrWhiteSpace(_options.PublicBaseUrl))
    {
      return $"{_options.PublicBaseUrl.TrimEnd('/')}/{_options.ContainerName}/{blobName}";
    }
    return _container.GetBlobClient(blobName).Uri.ToString();
  }


  /// <summary>Extensión de archivo según el tipo MIME validado por la aplicación.</summary>
  private static string ExtensionFor(string contentType) => contentType switch
  {
    "image/png" => ".png",
    "image/webp" => ".webp",
    _ => ".jpg",
  };
}
