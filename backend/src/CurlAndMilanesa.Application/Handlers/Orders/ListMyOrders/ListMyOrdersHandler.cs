using CurlAndMilanesa.Application.Services.Orders;
using CurlAndMilanesa.Domain.Orders;
using CurlAndMilanesa.Application.Common;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Orders.ListMyOrders;

/// <summary>Mediador de MediatR para el caso de uso ListMyOrdersQuery. Delega la lógica en el servicio de aplicación.</summary>
public sealed class ListMyOrdersHandler(OrderQueryService orders) : IRequestHandler<ListMyOrdersQuery, PagedResult<Order>>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<PagedResult<Order>> Handle(ListMyOrdersQuery request, CancellationToken ct)
  {
    return await orders.ListMineAsync(request.UserId, request.Page, request.PageSize, ct);
  }
}
