using CurlAndMilanesa.Domain.Orders;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Orders.GetOrderForUser;

/// <summary>Representa la solicitud GetOrderForUser.</summary>
public sealed record GetOrderForUserQuery(string OrderId, string? UserId, bool IsAdmin) : IRequest<Order>;
