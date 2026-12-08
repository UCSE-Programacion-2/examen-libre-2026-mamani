using CurlAndMilanesa.Application.Services.Orders;
using CurlAndMilanesa.Domain.Orders;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Orders.UpdateOrderStatus;

/// <summary>Mediador de MediatR para el caso de uso UpdateOrderStatusCommand. Delega la lógica en el servicio de aplicación.</summary>
public sealed class UpdateOrderStatusHandler(OrderStatusService status) : IRequestHandler<UpdateOrderStatusCommand, Order>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<Order> Handle(UpdateOrderStatusCommand request, CancellationToken ct)
  {
    return await status.UpdateStatusAsync(request.OrderId, request.Status, ct);
  }
}
