using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Domain.Orders;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Orders.ListMyOrders;

/// <summary>Representa la solicitud ListMyOrders.</summary>
public sealed record ListMyOrdersQuery(string UserId, int Page, int PageSize) : IRequest<PagedResult<Order>>;
