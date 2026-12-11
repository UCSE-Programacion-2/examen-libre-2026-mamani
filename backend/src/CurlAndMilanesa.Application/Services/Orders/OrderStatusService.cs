using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Exceptions;
using CurlAndMilanesa.Domain.Orders;

namespace CurlAndMilanesa.Application.Services.Orders;

/// <summary>Cambia el estado de un pedido. Cancelar devuelve stock exactamente una vez.</summary>
public sealed class OrderStatusService(IProductRepository products, IOrderRepository orders, IMembershipRepository memberships)
{
  /// <summary>Aplica la transición. "Cancelado" es final y las transiciones concurrentes no se pisan.</summary>
  /// <remarks>
  /// Solo quien gana la transición condicional (TryTransitionToCancelledAsync) repone stock, aunque haya cancelaciones concurrentes.
  /// Si falla la reposición a mitad, las líneas restantes no se reponen automáticamente (limitación conocida).
  /// </remarks>
  public async Task<Order> UpdateStatusAsync(string orderId, string status, CancellationToken ct)
  {
    var target = OrderStatusCodes.Parse(status);
    var order = await orders.GetByIdAsync(orderId, ct) ?? throw new NotFoundException("Order", orderId);

    if (!OrderStatusTransitions.CanTransition(order.Status, target))
    {
      throw new InvalidOrderStatusTransitionException();
    }

    if (target == OrderStatus.Cancelled)
    {
      if (!await orders.TryTransitionToCancelledAsync(orderId, ct))
      {
        return await orders.GetByIdAsync(orderId, ct) ?? throw new NotFoundException("Order", orderId);
      }

      await memberships.CancelByOrderAsync(orderId, CancellationToken.None);
      foreach (var item in order.Items)
      {
        await products.RestoreStockAsync(item.ProductId, item.Quantity, CancellationToken.None);
      }
      return Order.Restore(order.Id, order.UserId, order.CustomerName, order.Email,
          order.Items, order.CreatedAtUtc, OrderStatus.Cancelled);
    }

    var updated = Order.Restore(order.Id, order.UserId, order.CustomerName, order.Email,
        order.Items, order.CreatedAtUtc, order.Status);

    updated.ChangeStatus(target);

    if (!await orders.TryChangeStatusAsync(orderId, order.Status, target, ct))
    {
      throw new InvalidOrderStatusTransitionException();
    }

    return updated;
  }
}
