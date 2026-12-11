using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Application.Services.Orders;
using CurlAndMilanesa.Domain.Orders;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Orders.ListOrders;

/// <summary>Mediador de MediatR para el caso de uso ListOrdersQuery. Delega la lógica en el servicio de aplicación.</summary>
public sealed class ListOrdersHandler(OrderQueryService orders) : IRequestHandler<ListOrdersQuery, PagedResult<Order>>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<PagedResult<Order>> Handle(ListOrdersQuery request, CancellationToken ct)
  {
    return await orders.ListAsync(request.Filter, request.Page, request.PageSize, ct);
  }
}
