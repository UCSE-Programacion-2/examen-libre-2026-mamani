namespace CurlAndMilanesa.Domain.Orders;

/// <summary>Identifica los estados posibles de un pedido.</summary>
public enum OrderStatus
{
  Preparing,
  Ready,
  PickedUp,
  Cancelled
}
