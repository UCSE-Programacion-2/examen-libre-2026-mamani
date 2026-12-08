using CurlAndMilanesa.Domain.Orders;

namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Reúne los filtros y la paginación para consultar pedidos.</summary>
public sealed record OrderQuery(string? Text, OrderStatus? Status, bool? HasCombo, int Page, int PageSize);
