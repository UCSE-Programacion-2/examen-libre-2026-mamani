namespace CurlAndMilanesa.Domain.Orders;

/// <summary>Define las transiciones permitidas entre estados de pedido.</summary>
public static class OrderStatusTransitions
{
  /// <summary>Indica si se permite pasar del estado actual al estado solicitado.</summary>
  public static bool CanTransition(OrderStatus from, OrderStatus to) => from switch
  {
    OrderStatus.Preparing => to is OrderStatus.Ready or OrderStatus.Cancelled,
    OrderStatus.Ready => to is OrderStatus.PickedUp or OrderStatus.Cancelled,
    _ => false
  };
}
