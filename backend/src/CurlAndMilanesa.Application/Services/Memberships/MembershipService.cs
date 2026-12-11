using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Domain.Memberships;

namespace CurlAndMilanesa.Application.Services.Memberships;

public sealed class MembershipService(IMembershipRepository memberships, IClock clock)
{
  public Task<Membership?> GetActiveAsync(string userId, CancellationToken ct) =>
    memberships.GetActiveAsync(userId, clock.UtcNow, ct);
}
