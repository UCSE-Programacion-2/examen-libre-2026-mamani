using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Domain.Orders;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Orders.PlaceOrder;

/// <summary>Representa la solicitud PlaceOrder.</summary>
public sealed record PlaceOrderCommand(PlaceOrderInput Input) : IRequest<Order>;
