using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace CurlAndMilanesa.Infrastructure.Storage;

/// <summary>Crea al arrancar el contenedor de imágenes con lectura pública de blobs (imágenes del catálogo).</summary>
public sealed class BlobContainerInitializer(IOptions<BlobStorageOptions> options) : IHostedService
{

  /// <summary>Crea el contenedor si no existe. Idempotente.</summary>
  public async Task StartAsync(CancellationToken cancellationToken)
  {
    var container = new BlobContainerClient(options.Value.ConnectionString, options.Value.ContainerName);
    await container.CreateIfNotExistsAsync(PublicAccessType.Blob, cancellationToken: cancellationToken);
  }


  /// <summary>No hay recursos que liberar al detener la aplicación.</summary>
  public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
