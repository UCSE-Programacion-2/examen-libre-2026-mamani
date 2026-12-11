using System.Text.RegularExpressions;
using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Domain.Products;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Mappers;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Sessions;
using MongoDB.Bson;
using MongoDB.Driver;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Repositories;

/// <summary>Persiste y consulta productos en MongoDB.</summary>
internal sealed class ProductRepository(IMongoDatabase db) : MongoRepository<ProductDocument>(db.GetCollection<ProductDocument>("products")), IProductRepository
{
  /// <summary>Consulta productos con filtros, orden y paginación.</summary>
  public async Task<PagedResult<Product>> ListAsync(ProductQuery productQuery, CancellationToken ct)
  {
    var f = Builders<ProductDocument>.Filter;
    var filter = f.Empty;

    if (productQuery.Rubro is { } r) filter &= f.Eq(productDocument => productDocument.Rubro, r);

    if (productQuery.Category is { } c) filter &= f.Eq(productDocument => productDocument.Category, c);

    if (productQuery.MinProteina is > 0) filter &= f.Gte(productDocument => productDocument.ProteinasGramos, productQuery.MinProteina.Value);

    if (productQuery.MaxPrecio is > 0) filter &= f.Lte(productDocument => productDocument.Price, productQuery.MaxPrecio.Value);

    if (!string.IsNullOrWhiteSpace(productQuery.Text))
    {
      var re = new BsonRegularExpression
    (Regex.Escape(productQuery.Text.Trim()), "i");
      filter &= f.Or(f.Regex(productDocument => productDocument.Name, re), f.Regex(productDocument => productDocument.Description, re));
    }

    var s = Builders<ProductDocument>.Sort;

    var sort = productQuery.SortBy switch
    {
      ProductSortField.Name => productQuery.Descending ? s.Descending(productDocument => productDocument.Name) : s.Ascending(productDocument => productDocument.Name),
      ProductSortField.Price => productQuery.Descending ? s.Descending(productDocument => productDocument.Price) : s.Ascending(productDocument => productDocument.Price),
      ProductSortField.Proteinas => productQuery.Descending ? s.Descending(productDocument => productDocument.ProteinasGramos) : s.Ascending(productDocument => productDocument.ProteinasGramos),
      _ => productQuery.Descending ? s.Descending(productDocument => productDocument.Id) : s.Ascending(productDocument => productDocument.Id)
    };

    var page = await FindPagedAsync(filter, sort, productQuery.Page, productQuery.PageSize, ct);
    return new(page.Items.Select(ProductMapper.ToDomain).ToList(), page.Page, page.PageSize, page.TotalCount);
  }



  /// <summary>Busca un producto por identificador.</summary>
  public async Task<Product?> GetByIdAsync(int id, CancellationToken ct) { var d = await base.GetByIdAsync(id, ct); return d is null ? null : ProductMapper.ToDomain(d); }

  /// <summary>Guarda un producto nuevo.</summary>
  public Task InsertAsync(Product product, CancellationToken ct) => base.InsertAsync(ProductMapper.ToDocument(product), ct);

  /// <summary>Actualiza un producto existente.</summary>
  public Task ReplaceAsync(Product product, CancellationToken ct) => base.ReplaceAsync(product.Id, ProductMapper.ToDocument(product), ct);

  /// <summary>Elimina un producto e indica si existía.</summary>
  public Task<bool> DeleteAsync(int id, CancellationToken ct) => base.DeleteAsync(id, ct);

  /// <summary>Descuenta stock solo si alcanza, de forma atómica ante compras concurrentes.</summary>
  public async Task<bool> TryDecrementStockAsync(int id, int quantity, CancellationToken ct) => (await Collection.UpdateOneInSessionAsync(productDocument => productDocument.Id == id && productDocument.Stock >= quantity, Builders<ProductDocument>.Update.Inc(productDocument => productDocument.Stock, -quantity).Set(productDocument => productDocument.UpdatedAtUtc, DateTime.UtcNow), cancellationToken: ct)).ModifiedCount == 1;

  /// <summary>Devuelve unidades al stock de un producto.</summary>
  public async Task RestoreStockAsync(int id, int quantity, CancellationToken ct) => await Collection.UpdateOneInSessionAsync(productDocument => productDocument.Id == id, Builders<ProductDocument>.Update.Inc(productDocument => productDocument.Stock, quantity).Set(productDocument => productDocument.UpdatedAtUtc, DateTime.UtcNow), cancellationToken: ct);
}
