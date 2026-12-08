namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Datos de confirmación de un pedido.</summary>
public sealed record PlaceOrderRequest(IReadOnlyList<OrderItemRequest> Items, string? CustomerName, string? CustomerEmail);
