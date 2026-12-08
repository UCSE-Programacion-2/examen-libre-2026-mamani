using CurlAndMilanesa.Domain.Orders;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Orders.UpdateOrderStatus;

/// <summary>Representa la solicitud UpdateOrderStatus.</summary>
public sealed record UpdateOrderStatusCommand(string OrderId, string Status) : IRequest<Order>;
