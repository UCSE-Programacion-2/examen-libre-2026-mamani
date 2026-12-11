using System.Text.RegularExpressions;
using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Domain.Orders;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Mappers;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Sessions;
using MongoDB.Bson;
using MongoDB.Driver;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Repositories;

/// <summary>Persiste y consulta pedidos en MongoDB.</summary>
internal sealed class OrderRepository(IMongoDatabase db) : MongoRepository<OrderDocument>(db.GetCollection<OrderDocument>("orders")), IOrderRepository
{
  private static SortDefinition<OrderDocument> Newest => Builders<OrderDocument>.Sort.Descending(orderDocument => orderDocument.CreatedAtUtc)
                                                                                     .Descending(orderDocument => orderDocument.Id);
  private async Task<PagedResult<Order>> PageAsync(FilterDefinition<OrderDocument> filter, int page, int size, CancellationToken ct)
  {
    var orderDocument = await FindPagedAsync(filter, Newest, page, size, ct);

    return new(orderDocument.Items.Select(OrderMapper.ToDomain).ToList(), orderDocument.Page, orderDocument.PageSize, orderDocument.TotalCount);
  }

  /// <summary>Consulta pedidos con filtros y paginación.</summary>
  public Task<PagedResult<Order>> ListAsync(OrderQuery orderQuery, CancellationToken ct)
  {
    var filterOrderDocument = Builders<OrderDocument>.Filter; var filter = filterOrderDocument.Empty;
    if (!string.IsNullOrWhiteSpace(orderQuery.Text))
    {
      var regex = new BsonRegularExpression(Regex.Escape(orderQuery.Text.Trim()), "i");
      filter &= filterOrderDocument.Or(filterOrderDocument.Regex(orderDocument => orderDocument.CustomerName, regex),
        filterOrderDocument.Regex(orderDocument => orderDocument.Id, regex));
    }

    if (orderQuery.Status is { } status) filter &= filterOrderDocument.Eq(orderDocument => orderDocument.Status, status);

    if (orderQuery.HasCombo is { } combo) filter &= filterOrderDocument.Eq(orderDocument => orderDocument.HasCombo, combo);

    return PageAsync(filter, orderQuery.Page, orderQuery.PageSize, ct);
  }

  /// <summary>Consulta los pedidos paginados de un usuario.</summary>
  public Task<PagedResult<Order>> ListByUserIdAsync(string userId, int page, int pageSize, CancellationToken ct)
                                   => PageAsync(Builders<OrderDocument>.Filter.Eq(orderDocument => orderDocument.UserId, userId), page, pageSize, ct);

  /// <summary>Busca un pedido por identificador.</summary>
  public async Task<Order?> GetByIdAsync(string id, CancellationToken ct)
  {
    var orderDocument = await base.GetByIdAsync(id, ct);
    return orderDocument is null ? null : OrderMapper.ToDomain(orderDocument);
  }

  /// <summary>Guarda un pedido nuevo.</summary>
  public Task InsertAsync(Order order, CancellationToken ct) => base.InsertAsync(OrderMapper.ToDocument(order), ct);

  /// <summary>Cancela condicionalmente para que solo una operación pueda devolver el stock.</summary>
  public async Task<bool> TryTransitionToCancelledAsync(string id, CancellationToken ct) =>
                                                       (await Collection.UpdateOneInSessionAsync(orderDocument => orderDocument.Id == id &&
                                                        orderDocument.Status != OrderStatus.Cancelled,
                                                        Builders<OrderDocument>.Update.Set(orderDocument => orderDocument.Status, OrderStatus.Cancelled)
                                                        .Set(orderDocument => orderDocument.UpdatedAtUtc, DateTime.UtcNow), cancellationToken: ct)).ModifiedCount == 1;

  /// <summary>Cambia el estado solo si coincide con el esperado, evitando conflictos concurrentes.</summary>
  public async Task<bool> TryChangeStatusAsync(string id, OrderStatus expectedStatus, OrderStatus newStatus, CancellationToken ct) =>
                                              (await Collection.UpdateOneInSessionAsync(orderDocument => orderDocument.Id == id &&
                                              orderDocument.Status == expectedStatus, Builders<OrderDocument>
                                              .Update.Set(orderDocument => orderDocument.Status, newStatus)
                                                     .Set(orderDocument => orderDocument.UpdatedAtUtc, DateTime.UtcNow), cancellationToken: ct))
                                              .ModifiedCount == 1;
}
