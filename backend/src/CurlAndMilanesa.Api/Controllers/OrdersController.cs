using AutoMapper;
using MediatR;
using CurlAndMilanesa.Application.Handlers.Orders.PlaceOrder;
using CurlAndMilanesa.Application.Handlers.Orders.GetOrderForUser;
using CurlAndMilanesa.Application.Handlers.Orders.ListMyOrders;
using System.Security.Claims;
using FluentValidation;
using CurlAndMilanesa.Api.Validation;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurlAndMilanesa.Api.Controllers;

/// <summary>Gestiona la creación y consulta de pedidos.</summary>
[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IMediator mediator, IMapper mapper, IValidator<PlaceOrderRequest> validator, GuestCheckoutValidator guestValidator) : ControllerBase
{
    /// <summary>Confirma un pedido.</summary>
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Place(PlaceOrderRequest request, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);
        var authenticated = User.Identity?.IsAuthenticated == true;

        if (!authenticated) await guestValidator.ValidateAndThrowAsync(request, ct);

        var id = authenticated ? User.FindFirstValue("sub") : null;
        var name = authenticated ? User.FindFirstValue("name") : request.CustomerName;
        var email = authenticated ? User.FindFirstValue("email") : request.CustomerEmail;

        if (authenticated && (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(id)))
            throw new DomainValidationException("VALIDATION_ERROR", "El nombre y el correo son obligatorios.");

        var order = await mediator.Send(new PlaceOrderCommand(new PlaceOrderInput(request.Items.Select(i => new ProductQuantity(i.ProductId, i.Quantity)).ToArray(), name!, email!, id)), ct);

    return Created($"/api/orders/{Uri.EscapeDataString(order.Id)}", mapper.Map<OrderResponse>(order));
    }

    /// <summary>Devuelve un pedido propio (o cualquiera, si quien consulta es admin). Si no corresponde, responde 404.</summary>
    [HttpGet("{id}")]
    [Authorize]
    public async Task<OrderResponse> Get(string id, CancellationToken ct) =>
                                        mapper.Map<OrderResponse>(await mediator.Send(new GetOrderForUserQuery(id, User.FindFirstValue("sub"),
                                        User.IsInRole("admin")), ct));

    /// <summary>Lista los pedidos del usuario autenticado.</summary>
    [HttpGet]
    [Authorize]
    public async Task<PagedResponse<OrderResponse>> Mine([FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default) =>
                                                    (await mediator.Send(new ListMyOrdersQuery(User.FindFirstValue("sub")!,
                                                    page, pageSize), ct)).Map(o => mapper.Map<OrderResponse>(o));
}
