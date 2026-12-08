namespace CurlAndMilanesa.Domain.Orders;

/// <summary>Reúne los importes y cantidades calculados para un carrito.</summary>
public sealed record CartPricingResult(int Subtotal, int Discount, int Total, bool HasCombo, int TotalItems);
