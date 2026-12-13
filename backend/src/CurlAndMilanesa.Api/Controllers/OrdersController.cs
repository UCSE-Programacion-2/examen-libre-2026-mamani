using System.Security.Claims;
using AutoMapper;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Api.Validation;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Handlers.Orders.GetOrderForUser;
using CurlAndMilanesa.Application.Handlers.Orders.ListMyOrders;
using CurlAndMilanesa.Application.Handlers.Orders.PlaceOrder;
using CurlAndMilanesa.Domain.Common;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurlAndMilanesa.Api.Controllers;

/// <summary>Gestiona la creación y consulta de pedidos.</summary>
[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IMediator mediator, IMapper mapper, IValidator<PlaceOrderRequest> validator, GuestCheckoutValidator guestValidator,
                                    IValidator<PageQuery> pageValidator) : ControllerBase
{
  /// <summary>Confirma un pedido de cliente invitado o autenticado.</summary>
  /// <remarks>
  /// Sin sesión, <c>customerName</c> y <c>customerEmail</c> son obligatorios. Con sesión se usan el nombre y el correo de la cuenta.
  /// </remarks>
  /// <response code="201">Pedido creado. El encabezado <c>Location</c> apunta al pedido.</response>
  /// <response code="401">Se envió un token inválido o vencido: el cliente debe renovar la sesión (no se toma como invitado).</response>
  /// <response code="404">Algún producto no existe (<c>NOT_FOUND</c>).</response>
  /// <response code="409">Falta stock de algún producto (<c>OUT_OF_STOCK</c>).</response>
  /// <response code="422">Datos inválidos (<c>VALIDATION_ERROR</c>) o carrito vacío (<c>EMPTY_CART</c>).</response>
  [HttpPost]
  [AllowAnonymous]
  [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
  public async Task<IActionResult> Place(PlaceOrderRequest request, CancellationToken ct)
  {
    var authenticated = User.Identity?.IsAuthenticated == true;

    // AllowAnonymous ignora un token inválido o vencido; sin esta comprobación se trataría como invitado (422).
    if (!authenticated && Request.Headers.ContainsKey("Authorization")) return Unauthorized();

    await validator.ValidateAndThrowAsync(request, ct);

    if (!authenticated) await guestValidator.ValidateAndThrowAsync(request, ct);

    var id = authenticated ? User.FindFirstValue("sub") : null;
    var name = authenticated ? User.FindFirstValue("name") : request.CustomerName;
    var email = authenticated ? User.FindFirstValue("email") : request.CustomerEmail;

    if (authenticated && (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(id)))
      throw new DomainValidationException("VALIDATION_ERROR", "El nombre y el correo son obligatorios.");

    var order = await mediator.Send(new PlaceOrderCommand(new PlaceOrderInput(request.Items.Select(orderItem => new ProductQuantity(orderItem.ProductId, orderItem.Quantity)).ToArray(), name!, email!, id)), ct);

    return Created($"/api/orders/{Uri.EscapeDataString(order.Id)}", mapper.Map<OrderResponse>(order));
  }

  /// <summary>Devuelve un pedido propio (o cualquiera, si quien consulta es admin). Si no corresponde, responde 404.</summary>
  /// <param name="id">Identificador del pedido.</param>
  /// <param name="ct">Token de cancelación de la solicitud.</param>
  /// <response code="200">Pedido encontrado.</response>
  /// <response code="401">Falta el token o es inválido.</response>
  /// <response code="404">No existe o no pertenece al usuario (<c>NOT_FOUND</c>).</response>
  [HttpGet("{id}")]
  [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  [Authorize]
  public async Task<OrderResponse> Get(string id, CancellationToken ct) =>
                                      mapper.Map<OrderResponse>(await mediator.Send(new GetOrderForUserQuery(id, User.FindFirstValue("sub"),
                                      User.IsInRole("admin")), ct));

  /// <summary>Lista los pedidos del usuario autenticado.</summary>
  /// <param name="page">Página (desde 1).</param>
  /// <param name="pageSize">Elementos por página.</param>
  /// <param name="ct">Token de cancelación de la solicitud.</param>
  /// <response code="200">Página de pedidos propios.</response>
  /// <response code="401">Falta el token o es inválido.</response>
  [HttpGet]
  [ProducesResponseType(typeof(PagedResponse<OrderResponse>), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [Authorize]
  public async Task<PagedResponse<OrderResponse>> Mine([FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
  {
    await pageValidator.ValidateAndThrowAsync(new PageQuery(page, pageSize), ct);
    return (await mediator.Send(new ListMyOrdersQuery(User.FindFirstValue("sub")!, page, pageSize), ct))
        .Map(order => mapper.Map<OrderResponse>(order));
  }
}
