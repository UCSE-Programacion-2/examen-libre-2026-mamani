using CurlAndMilanesa.Domain.Common;

namespace CurlAndMilanesa.Domain.Orders;

/// <summary>Convierte estados de pedido a códigos externos y viceversa.</summary>
public static class OrderStatusCodes
{
  /// <summary>Obtiene el código externo de un estado.</summary>
  public static string Code(OrderStatus status) => status switch
  {
    OrderStatus.Preparing => "PREPARING",
    OrderStatus.Ready => "READY",
    OrderStatus.PickedUp => "PICKED_UP",
    OrderStatus.Cancelled => "CANCELLED",
    _ => throw new DomainValidationException("VALIDATION_ERROR", "El estado no es válido.")
  };

  /// <summary>Interpreta un código externo como estado de pedido.</summary>
  public static OrderStatus Parse(string status) => status switch
  {
    "PREPARING" => OrderStatus.Preparing,
    "READY" => OrderStatus.Ready,
    "PICKED_UP" => OrderStatus.PickedUp,
    "CANCELLED" => OrderStatus.Cancelled,
    _ => throw new DomainValidationException("VALIDATION_ERROR", "El estado no es válido.")
  };
}
