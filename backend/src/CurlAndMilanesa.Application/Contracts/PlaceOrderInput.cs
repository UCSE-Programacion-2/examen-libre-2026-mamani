namespace CurlAndMilanesa.Application.Contracts;

/// <summary>Reúne el carrito y los datos del cliente para confirmar un pedido.</summary>
public sealed record PlaceOrderInput(IReadOnlyList<ProductQuantity> Items, string? CustomerName = null,
    string? CustomerEmail = null, string? UserId = null);
