namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>
/// Puerto de almacenamiento de imágenes de producto. Implementado por Azure Blob Storage (Azurite en local).
/// La base de datos guarda solo el nombre del blob; la URL pública se calcula con <see cref="GetPublicUrl"/>.
/// </summary>
public interface IProductImageStorage
{
  /// <summary>Sube una imagen nueva del producto y devuelve el nombre del blob creado.</summary>
  Task<string> UploadAsync(int productId, Stream content, string contentType, CancellationToken ct);


  /// <summary>Elimina un blob. No falla si el blob no existe (por ejemplo, imágenes semilla aún no subidas).</summary>
  Task DeleteAsync(string blobName, CancellationToken ct);


  /// <summary>Devuelve la URL pública que el frontend usa para mostrar la imagen.</summary>
  string GetPublicUrl(string blobName);
}
