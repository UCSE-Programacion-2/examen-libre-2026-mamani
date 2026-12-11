using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Sessions;
using MongoDB.Driver;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Repositories;

/// <summary>Ofrece operaciones comunes para colecciones de documentos auditables.</summary>
internal abstract class MongoRepository<TDocument>(IMongoCollection<TDocument> collection) where TDocument : AuditableDocument
{
  protected IMongoCollection<TDocument> Collection { get; } = collection;

  protected Task<TDocument> GetByIdAsync<TId>(TId id, CancellationToken ct) =>
  Collection.FindInSession(Builders<TDocument>.Filter.Eq("_id", id)).FirstOrDefaultAsync(ct);

  protected Task InsertAsync(TDocument document, CancellationToken ct) =>
  Collection.InsertOneInSessionAsync(document, cancellationToken: ct);

  protected async Task ReplaceAsync<TId>(TId id, TDocument document, CancellationToken ct)
  {
    var existing = await GetByIdAsync(id, ct);
    if (existing is not null) document.CreatedAtUtc = existing.CreatedAtUtc;

    document.UpdatedAtUtc = DateTime.UtcNow;

    await Collection.ReplaceOneInSessionAsync(Builders<TDocument>.Filter.Eq("_id", id), document, cancellationToken: ct);
  }

  protected async Task<bool> DeleteAsync<TId>(TId id, CancellationToken ct) =>
  (await Collection.DeleteOneInSessionAsync(Builders<TDocument>.Filter.Eq("_id", id), ct)).DeletedCount == 1;
  protected async Task<PagedResult<TDocument>> FindPagedAsync(FilterDefinition<TDocument> filter, SortDefinition<TDocument> sort, int page, int pageSize, CancellationToken ct)
  {
    var count = await Collection.CountDocumentsInSessionAsync(filter, cancellationToken: ct);

    var items = await Collection.FindInSession(filter).Sort(sort).Skip(checked((page - 1) * pageSize)).Limit(pageSize).ToListAsync(ct);

    return new(items, page, pageSize, count);
  }
}
