using AutoMapper;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Api.Validation;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Handlers.Orders.ListOrders;
using CurlAndMilanesa.Application.Handlers.Orders.UpdateOrderStatus;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurlAndMilanesa.Api.Controllers.Admin;

/// <summary>Gestiona pedidos para administración.</summary>
[ApiController]
[Route("api/admin/orders")]
[Authorize(Policy = "AdminOnly")]
public sealed class AdminOrdersController(IMediator mediator, IMapper mapper, IValidator<UpdateOrderStatusRequest> validator,
                                         IValidator<PageQuery> pageValidator) : ControllerBase
{

  /// <summary>Lista los pedidos del backoffice con filtros por texto, estado y tipo (Combo o Simple).</summary>
  /// <param name="query">Texto a buscar.</param>
  /// <param name="status">Filtra por estado del pedido.</param>
  /// <param name="type">Filtra por tipo: <c>Combo</c> o <c>Simple</c>.</param>
  /// <param name="page">Página (desde 1).</param>
  /// <param name="pageSize">Elementos por página.</param>
  /// <param name="ct">Token de cancelación de la solicitud.</param>
  /// <response code="200">Página de pedidos.</response>
  /// <response code="401">Falta el token o es inválido.</response>
  /// <response code="403">La cuenta no es administradora.</response>
  [HttpGet]
  [ProducesResponseType(typeof(PagedResponse<OrderResponse>), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  public async Task<PagedResponse<OrderResponse>> List([FromQuery] string? query, [FromQuery] string? status,
                                                       [FromQuery] string? type, [FromQuery] int page = 1,
                                                       [FromQuery] int pageSize = 50, CancellationToken ct = default)
  {
    await pageValidator.ValidateAndThrowAsync(new PageQuery(page, pageSize), ct);
    return (await mediator.Send(new ListOrdersQuery(new OrderFilter(query, status, type), page, pageSize), ct))
        .Map(order => mapper.Map<OrderResponse>(order));
  }


  /// <summary>Actualiza el estado de un pedido.</summary>
  /// <param name="id">Identificador del pedido.</param>
  /// <param name="request">Nuevo estado del pedido.</param>
  /// <param name="ct">Token de cancelación de la solicitud.</param>
  /// <response code="200">Estado actualizado.</response>
  /// <response code="401">Falta el token o es inválido.</response>
  /// <response code="403">La cuenta no es administradora.</response>
  /// <response code="404">No existe el pedido (<c>NOT_FOUND</c>).</response>
  /// <response code="422">Estado inválido (<c>VALIDATION_ERROR</c>) o transición no permitida (<c>INVALID_STATUS_TRANSITION</c>).</response>
  [HttpPatch("{id}/status")]
  [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
  public async Task<OrderResponse> UpdateStatus(string id, UpdateOrderStatusRequest request, CancellationToken ct)
  {
    await validator.ValidateAndThrowAsync(request, ct);
    return mapper.Map<OrderResponse>(await mediator.Send(new UpdateOrderStatusCommand(id, request.Status), ct));
  }
}
