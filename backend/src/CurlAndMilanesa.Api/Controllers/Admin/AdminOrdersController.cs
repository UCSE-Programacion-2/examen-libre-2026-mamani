using AutoMapper;
using MediatR;
using CurlAndMilanesa.Application.Handlers.Orders.ListOrders;
using CurlAndMilanesa.Application.Handlers.Orders.UpdateOrderStatus;
using CurlAndMilanesa.Api.Contracts;
using FluentValidation;
using CurlAndMilanesa.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurlAndMilanesa.Api.Controllers.Admin;

/// <summary>Gestiona pedidos para administración.</summary>
[ApiController]
[Route("api/admin/orders")]
[Authorize(Policy = "AdminOnly")]
public sealed class AdminOrdersController(IMediator mediator, IMapper mapper, IValidator<UpdateOrderStatusRequest> validator) : ControllerBase
{

  /// <summary>Lista los pedidos del backoffice con filtros por texto, estado y tipo (Combo o Simple).</summary>
  [HttpGet]
  public async Task<PagedResponse<OrderResponse>> List([FromQuery] string? query, [FromQuery] string? status,
                                                       [FromQuery] string? type, [FromQuery] int page = 1,
                                                       [FromQuery] int pageSize = 50, CancellationToken ct = default) =>
      (await mediator.Send(new ListOrdersQuery(new OrderFilter(query, status, type), page, pageSize), ct))
                      .Map(o => mapper.Map<OrderResponse>(o));


  /// <summary>Actualiza el estado de un pedido.</summary>
  [HttpPatch("{id}/status")]
  public async Task<OrderResponse> UpdateStatus(string id, UpdateOrderStatusRequest request, CancellationToken ct)
  {
    await validator.ValidateAndThrowAsync(request, ct);
    return mapper.Map<OrderResponse>(await mediator.Send(new UpdateOrderStatusCommand(id, request.Status), ct));
  }
}
