using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Services.Catalog;

namespace CurlAndMilanesa.Api.Seeding;

/// <summary>
/// Sube al arrancar las imágenes iniciales del catálogo. Solo actúa si <c>Catalog:ImagesDirectory</c> está configurado
/// (Development) y solo para productos que todavía no tienen imagen, así que no vuelve a subir en cada arranque.
/// </summary>

/// <remarks>
/// Corre después del seed de productos de MongoDB porque se registra después de AddMongoPersistence.
/// Un fallo en una imagen se registra como advertencia y no impide arrancar la API: la imagen es recuperable con el endpoint admin.
/// </remarks>
public sealed class CatalogImageSeeder(IServiceScopeFactory scopes, IConfiguration configuration, IHostEnvironment environment,
                                      ILogger<CatalogImageSeeder> logger) : IHostedService
{
  /// <summary>Recorre los productos sin imagen y sube el archivo correspondiente si existe.</summary>
  public async Task StartAsync(CancellationToken cancellationToken)
  {
    var configured = configuration["Catalog:ImagesDirectory"];
    if (string.IsNullOrWhiteSpace(configured))
    {
      return;
    }

    var directory = Path.GetFullPath(Path.Combine(environment.ContentRootPath, configured));
    if (!Directory.Exists(directory))
    {
      logger.LogWarning("No se cargan imágenes del catálogo: no existe la carpeta {Directory}.", directory);
      return;
    }

    // Los servicios de aplicación son scoped y este hosted service es singleton: se usa un scope propio.
    await using var scope = scopes.CreateAsyncScope();

    var catalog = scope.ServiceProvider.GetRequiredService<ProductCatalogService>();

    var images = scope.ServiceProvider.GetRequiredService<ProductImageService>();

    var page = await catalog.ListAsync(new ProductFilter(PageSize: 100), cancellationToken);

    foreach (var product in page.Items.Where(catalogProduct => string.IsNullOrEmpty(catalogProduct.Image)))
    {

      if (!CatalogImageFiles.FileByProductId.TryGetValue(product.Id, out var fileName))
      {
        continue;
      }


      var path = Path.Combine(directory, fileName);
      if (!File.Exists(path))
      {
        logger.LogWarning("Falta la imagen {File} del producto {ProductId}.", path, product.Id);
        continue;
      }


      try
      {
        await using var stream = File.OpenRead(path);
        await images.UploadAsync(product.Id, stream, ContentTypeFor(fileName), stream.Length, cancellationToken);
        logger.LogInformation("Imagen inicial cargada para el producto {ProductId}.", product.Id);
      }
      catch (Exception ex) when (ex is not OperationCanceledException)
      {
        logger.LogWarning(ex, "No se pudo cargar la imagen del producto {ProductId}.", product.Id);
      }

    }
  }


  /// <summary>No hay recursos que liberar al detener la aplicación.</summary>
  public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;


  /// <summary>Tipo MIME según la extensión del archivo de origen.</summary>
  private static string ContentTypeFor(string fileName) => Path.GetExtension(fileName).ToLowerInvariant() switch
  {
    ".png" => "image/png",
    ".webp" => "image/webp",
    _ => "image/jpeg",
  };
}
