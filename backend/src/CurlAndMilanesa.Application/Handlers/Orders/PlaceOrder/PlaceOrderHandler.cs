using CurlAndMilanesa.Application.Services.Orders;
using CurlAndMilanesa.Domain.Orders;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Orders.PlaceOrder;

/// <summary>Mediador de MediatR para el caso de uso PlaceOrderCommand. Delega la lógica en el servicio de aplicación.</summary>
public sealed class PlaceOrderHandler(OrderPlacementService placement) : IRequestHandler<PlaceOrderCommand, Order>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<Order> Handle(PlaceOrderCommand request, CancellationToken ct)
  {
    return await placement.PlaceAsync(request.Input, ct);
  }
}
