using CurlAndMilanesa.Domain.Orders;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Mappers;

/// <summary>Convierte pedidos entre dominio y persistencia.</summary>
internal static class OrderMapper
{
  /// <summary>Rehidrata un pedido desde su documento.</summary>
  public static Order ToDomain(OrderDocument orderDocument) => Order.Restore(orderDocument.Id, orderDocument.UserId,
                                                                             orderDocument.CustomerName, orderDocument.Email,
                                                                             orderDocument.Items.Select(orderItem =>
                                                                             new OrderItem(orderItem.ProductId, orderItem.Name, orderItem.UnitPrice,
                                                                                           orderItem.Quantity, orderItem.Rubro)),
                                                                                          new DateTimeOffset(orderDocument.CreatedAtUtc, TimeSpan.Zero),
                                                                                          orderDocument.Status);
  /// <summary>Convierte un pedido en documento persistible.</summary>
  public static OrderDocument ToDocument(Order order) => new()
  {
    Id = order.Id,
    UserId = order.UserId,
    CustomerName = order.CustomerName,
    Email = order.Email,
    CreatedAtUtc = order.CreatedAtUtc.UtcDateTime,
    Status = order.Status,
    HasCombo = order.HasCombo,

    Items = order.Items.Select(items => new OrderItemDocument
    {
      ProductId = items.ProductId,
      Name = items.Name,
      UnitPrice = items.UnitPrice,
      Quantity = items.Quantity,
      Rubro = items.Rubro
    }).ToList()

  };
}
