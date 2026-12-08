using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Domain.Orders;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Orders.ListOrders;

/// <summary>Representa la solicitud ListOrders.</summary>
public sealed record ListOrdersQuery(OrderFilter Filter, int Page, int PageSize) : IRequest<PagedResult<Order>>;
