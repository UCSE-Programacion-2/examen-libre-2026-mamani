using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Domain.Products;

namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Define el acceso al catálogo y las operaciones de stock.</summary>
public interface IProductRepository
{
  /// <summary>Consulta productos con filtros y paginación.</summary>
  Task<PagedResult<Product>> ListAsync(ProductQuery query, CancellationToken ct);

  /// <summary>Busca un producto por identificador.</summary>
  Task<Product?> GetByIdAsync(int id, CancellationToken ct);

  /// <summary>Guarda un producto nuevo.</summary>
  Task InsertAsync(Product product, CancellationToken ct);

  /// <summary>Actualiza un producto existente.</summary>
  Task ReplaceAsync(Product product, CancellationToken ct);

  /// <summary>Elimina un producto e indica si existía.</summary>
  Task<bool> DeleteAsync(int id, CancellationToken ct);

  /// <summary>Descuenta stock si hay cantidad suficiente y devuelve si se realizó.</summary>
  /// <remarks>La comprobación y el descuento deben ser atómicos para evitar ventas concurrentes del mismo stock.</remarks>
  Task<bool> TryDecrementStockAsync(int id, int quantity, CancellationToken ct);

  /// <summary>Devuelve al inventario la cantidad indicada de un producto.</summary>
  /// <remarks>La actualización debe ser atómica para no perder cambios concurrentes.</remarks>
  Task RestoreStockAsync(int id, int quantity, CancellationToken ct);
}
