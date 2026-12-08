using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Exceptions;
using CurlAndMilanesa.Domain.Orders;

namespace CurlAndMilanesa.Application.Services.Orders;

/// <summary>Consultas de pedidos: detalle con control de acceso, historial propio y listado administrativo.</summary>
public sealed class OrderQueryService(IOrderRepository orders)
{
  /// <summary>Devuelve el pedido si es del usuario o si quien consulta es admin. Si no, NotFound (no revela existencia).</summary>
  public async Task<Order> GetForUserAsync(string orderId, string? userId, bool isAdmin, CancellationToken ct)
  {
    var order = await orders.GetByIdAsync(orderId, ct);
    if (order is null || (!isAdmin && (string.IsNullOrEmpty(userId) || order.UserId != userId)))
    {
      throw new NotFoundException("Order", orderId);
    }
    return order;
  }


  /// <summary>Historial paginado de pedidos de un usuario, del más nuevo al más viejo.</summary>
  public Task<PagedResult<Order>> ListMineAsync(string userId, int page, int pageSize, CancellationToken ct) =>
                                                orders.ListByUserIdAsync(userId, page, pageSize, ct);


  /// <summary>Listado administrativo con filtros de texto, estado y tipo (Combo o Simple).</summary>
  public Task<PagedResult<Order>> ListAsync(OrderFilter filter, int page, int pageSize, CancellationToken ct)
  {
    OrderStatus? status = filter.Status is null or "" or "Todos" ? null : OrderStatusCodes.Parse(filter.Status);
    bool? hasCombo = filter.Type switch
    {
      "Combo" => true,
      "Simple" => false,
      _ => null
    };
    return orders.ListAsync(new OrderQuery(filter.Query?.Trim(), status, hasCombo, page, pageSize), ct);
  }
}
