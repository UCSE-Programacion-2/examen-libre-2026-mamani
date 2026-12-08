using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Domain.Orders;

namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Define las operaciones de persistencia y consulta de pedidos.</summary>
public interface IOrderRepository
{
  /// <summary>Consulta pedidos con filtros y paginación.</summary>
  Task<PagedResult<Order>> ListAsync(OrderQuery query, CancellationToken ct);

  /// <summary>Busca un pedido por identificador.</summary>
  Task<Order?> GetByIdAsync(string id, CancellationToken ct);

  /// <summary>Consulta una página de pedidos de una cuenta.</summary>
  Task<PagedResult<Order>> ListByUserIdAsync(string userId, int page, int pageSize, CancellationToken ct);

  /// <summary>Guarda un pedido nuevo.</summary>
  Task InsertAsync(Order order, CancellationToken ct);

  /// <summary>Cancela un pedido si aún no estaba cancelado.</summary>
  /// <remarks>La transición condicional permite que solo una cancelación devuelva el stock.</remarks>
  Task<bool> TryTransitionToCancelledAsync(string id, CancellationToken ct);

  /// <summary>Cambia el estado si coincide con el esperado.</summary>
  Task<bool> TryChangeStatusAsync(string id, OrderStatus expectedStatus, OrderStatus newStatus, CancellationToken ct);
}
