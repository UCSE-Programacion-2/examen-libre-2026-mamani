using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CurlAndMilanesa.Infrastructure.Extensions;

/// <summary>Registro del almacenamiento de imágenes en el contenedor de dependencias.</summary>
public static class StorageServiceCollectionExtensions
{
  /// <summary>
  /// Registra el puerto de imágenes con Azure Blob Storage, valida la configuración al arrancar y crea el contenedor.
  /// </summary>
  public static IServiceCollection AddBlobImageStorage(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddOptions<BlobStorageOptions>()
        .Bind(configuration.GetSection(BlobStorageOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();
    services.AddSingleton<IProductImageStorage, AzureBlobImageStorage>();
    services.AddHostedService<BlobContainerInitializer>();
    return services;
  }
}
