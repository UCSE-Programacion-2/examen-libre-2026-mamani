using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Services.Memberships;
using CurlAndMilanesa.Domain.Memberships;
using Xunit;

namespace CurlAndMilanesa.UnitTests;

public sealed class MembershipServiceTests
{
  [Fact]
  public async Task Returns_active_membership_for_user_at_clock_time()
  {
    var now = new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.Zero);
    var expected = new Membership("MB-2049-1", "user-1", "CM-2049", 9, "Pase Mensual Musculación",
      now.AddDays(-1), now.AddDays(29), MembershipStatus.Active);
    var repository = new FakeMembershipRepository { Active = expected };
    var service = new MembershipService(repository, new FixedClock(now));

    var result = await service.GetActiveAsync("user-1", CancellationToken.None);

    Assert.Same(expected, result);
    Assert.Equal("user-1", repository.LastUserId);
    Assert.Equal(now, repository.LastNow);
  }

  [Fact]
  public async Task Returns_null_when_user_has_no_active_membership()
  {
    var service = new MembershipService(new FakeMembershipRepository(), new FixedClock(DateTimeOffset.UtcNow));

    Assert.Null(await service.GetActiveAsync("user-1", CancellationToken.None));
  }

  private sealed class FixedClock(DateTimeOffset now) : IClock
  {
    public DateTimeOffset UtcNow { get; } = now;
  }

  private sealed class FakeMembershipRepository : IMembershipRepository
  {
    public Membership? Active { get; init; }
    public string? LastUserId { get; private set; }
    public DateTimeOffset LastNow { get; private set; }

    public Task InsertAsync(Membership membership, CancellationToken ct) => Task.CompletedTask;

    public Task<bool> ExistsForOrderAsync(string orderId, CancellationToken ct) => Task.FromResult(false);

    public Task<Membership?> GetActiveAsync(string userId, DateTimeOffset now, CancellationToken ct)
    {
      LastUserId = userId;
      LastNow = now;
      return Task.FromResult(Active);
    }

    public Task CancelByOrderAsync(string orderId, CancellationToken ct) => Task.CompletedTask;
  }
}
