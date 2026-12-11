using CurlAndMilanesa.Domain.Memberships;

namespace CurlAndMilanesa.Application.Abstractions;

public interface IMembershipRepository
{
  Task InsertAsync(Membership membership, CancellationToken ct);

  /// <summary>Indica si ya existen membresías para el pedido (idempotencia del backfill).</summary>
  Task<bool> ExistsForOrderAsync(string orderId, CancellationToken ct);
  Task<Membership?> GetActiveAsync(string userId, DateTimeOffset now, CancellationToken ct);
  Task CancelByOrderAsync(string orderId, CancellationToken ct);
}
