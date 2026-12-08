using CurlAndMilanesa.Application.Services.Orders;
using CurlAndMilanesa.Domain.Orders;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Orders.GetOrderForUser;

/// <summary>Mediador de MediatR para el caso de uso GetOrderForUserQuery. Delega la lógica en el servicio de aplicación.</summary>
public sealed class GetOrderForUserHandler(OrderQueryService orders) : IRequestHandler<GetOrderForUserQuery, Order>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<Order> Handle(GetOrderForUserQuery request, CancellationToken ct)
  {
    return await orders.GetForUserAsync(request.OrderId, request.UserId, request.IsAdmin, ct);
  }
}
