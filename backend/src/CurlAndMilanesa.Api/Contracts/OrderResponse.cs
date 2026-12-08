namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Datos públicos de un pedido.</summary>
public sealed record OrderResponse(string Id, string Customer, string Email,
                                    IReadOnlyList<OrderItemResponse> Items, int Subtotal, int Savings, int Total,
                                    bool HasCombo, string Status, DateTimeOffset CreatedAtUtc, int TotalItems);
