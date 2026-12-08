using CurlAndMilanesa.Domain.Orders;

namespace CurlAndMilanesa.Application.Contracts;

/// <summary>Contiene el estado solicitado para un pedido.</summary>
public sealed record UpdateOrderStatusInput(OrderStatus Status);
