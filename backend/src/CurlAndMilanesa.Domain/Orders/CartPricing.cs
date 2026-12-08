using CurlAndMilanesa.Domain.Products;

namespace CurlAndMilanesa.Domain.Orders;

/// <summary>Calcula los importes y el combo aplicables a las líneas de un pedido.</summary>
public static class CartPricing
{
  /// <summary>Obtiene el subtotal, descuento, total y cantidad de artículos del carrito.</summary>
  public static CartPricingResult Calculate(IEnumerable<OrderItem> items)
  {
    var lines = items.ToArray();
    var subtotal = lines.Sum(item => checked(item.UnitPrice * item.Quantity));
    var hasCombo = lines.Any(item => item.Rubro == Rubro.Rotiseria)
        && lines.Any(item => item.Rubro == Rubro.Gimnasio);

    // En importes positivos, redondear la mitad hacia arriba reproduce Math.round del frontend.
    var discount = hasCombo ? checked((int)Math.Round(subtotal * 0.10m, MidpointRounding.AwayFromZero)) : 0;

    return new CartPricingResult(subtotal, discount, subtotal - discount, hasCombo, lines.Sum(item => item.Quantity));
  }
}
