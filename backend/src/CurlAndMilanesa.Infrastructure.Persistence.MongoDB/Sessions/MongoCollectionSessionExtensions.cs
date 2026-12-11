using System.Linq.Expressions;
using MongoDB.Driver;

namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Sessions;

/// <summary>Operaciones de colección que usan la sesión de transacción activa cuando existe.</summary>
internal static class MongoCollectionSessionExtensions
{
  public static Task InsertOneInSessionAsync<TDocument>(this IMongoCollection<TDocument> collection, TDocument document, CancellationToken cancellationToken) =>
    MongoSessionContext.Current is { } session
      ? collection.InsertOneAsync(session, document, cancellationToken: cancellationToken)
      : collection.InsertOneAsync(document, cancellationToken: cancellationToken);

  public static Task<ReplaceOneResult> ReplaceOneInSessionAsync<TDocument>(this IMongoCollection<TDocument> collection, FilterDefinition<TDocument> filter,
    TDocument replacement, CancellationToken cancellationToken) =>
    MongoSessionContext.Current is { } session
      ? collection.ReplaceOneAsync(session, filter, replacement, cancellationToken: cancellationToken)
      : collection.ReplaceOneAsync(filter, replacement, cancellationToken: cancellationToken);

  public static Task<UpdateResult> UpdateOneInSessionAsync<TDocument>(this IMongoCollection<TDocument> collection, FilterDefinition<TDocument> filter,
    UpdateDefinition<TDocument> update, CancellationToken cancellationToken) =>
    MongoSessionContext.Current is { } session
      ? collection.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken)
      : collection.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);

  public static Task<UpdateResult> UpdateManyInSessionAsync<TDocument>(this IMongoCollection<TDocument> collection, FilterDefinition<TDocument> filter,
    UpdateDefinition<TDocument> update, CancellationToken cancellationToken) =>
    MongoSessionContext.Current is { } session
      ? collection.UpdateManyAsync(session, filter, update, cancellationToken: cancellationToken)
      : collection.UpdateManyAsync(filter, update, cancellationToken: cancellationToken);

  public static Task<DeleteResult> DeleteOneInSessionAsync<TDocument>(this IMongoCollection<TDocument> collection, FilterDefinition<TDocument> filter,
    CancellationToken cancellationToken) =>
    MongoSessionContext.Current is { } session
      ? collection.DeleteOneAsync(session, filter, cancellationToken: cancellationToken)
      : collection.DeleteOneAsync(filter, cancellationToken: cancellationToken);

  public static Task<long> CountDocumentsInSessionAsync<TDocument>(this IMongoCollection<TDocument> collection, FilterDefinition<TDocument> filter,
    CancellationToken cancellationToken) =>
    MongoSessionContext.Current is { } session
      ? collection.CountDocumentsAsync(session, filter, cancellationToken: cancellationToken)
      : collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

  public static async Task<TDocument?> FindOneAndUpdateInSessionAsync<TDocument>(this IMongoCollection<TDocument> collection, Expression<Func<TDocument, bool>> filter,
    UpdateDefinition<TDocument> update, FindOneAndUpdateOptions<TDocument> options, CancellationToken cancellationToken) =>
    MongoSessionContext.Current is { } session
      ? await collection.FindOneAndUpdateAsync(session, filter, update, options, cancellationToken)
      : await collection.FindOneAndUpdateAsync(filter, update, options, cancellationToken);

  public static IFindFluent<TDocument, TDocument> FindInSession<TDocument>(this IMongoCollection<TDocument> collection, FilterDefinition<TDocument> filter) =>
    MongoSessionContext.Current is { } session ? collection.Find(session, filter) : collection.Find(filter);

  public static IFindFluent<TDocument, TDocument> FindInSession<TDocument>(this IMongoCollection<TDocument> collection, Expression<Func<TDocument, bool>> filter) =>
    MongoSessionContext.Current is { } session ? collection.Find(session, filter) : collection.Find(filter);

  public static Task<UpdateResult> UpdateOneInSessionAsync<TDocument>(this IMongoCollection<TDocument> collection, Expression<Func<TDocument, bool>> filter,
    UpdateDefinition<TDocument> update, CancellationToken cancellationToken) =>
    MongoSessionContext.Current is { } session
      ? collection.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken)
      : collection.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);

  public static Task<UpdateResult> UpdateManyInSessionAsync<TDocument>(this IMongoCollection<TDocument> collection, Expression<Func<TDocument, bool>> filter,
    UpdateDefinition<TDocument> update, CancellationToken cancellationToken) =>
    MongoSessionContext.Current is { } session
      ? collection.UpdateManyAsync(session, filter, update, cancellationToken: cancellationToken)
      : collection.UpdateManyAsync(filter, update, cancellationToken: cancellationToken);

  public static IFindFluent<TDocument, TDocument> FindInSession<TDocument>(this IMongoCollection<TDocument> collection, Expression<Func<TDocument, bool>> filter,
    FindOptions options) =>
    MongoSessionContext.Current is { } session ? collection.Find(session, filter, options) : collection.Find(filter, options);

  public static IFindFluent<TDocument, TDocument> FindInSession<TDocument>(this IMongoCollection<TDocument> collection, FilterDefinition<TDocument> filter,
    FindOptions options) =>
    MongoSessionContext.Current is { } session ? collection.Find(session, filter, options) : collection.Find(filter, options);
}
