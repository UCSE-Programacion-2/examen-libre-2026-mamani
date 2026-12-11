using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Domain.Memberships;
using Xunit;

namespace CurlAndMilanesa.UnitTests;

public sealed class MembershipResponseTests
{
  [Fact]
  public void From_maps_only_the_fields_the_client_needs()
  {
    var starts = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.Zero);
    var ends = starts.AddMonths(1);
    var membership = new Membership("MB-2049-1", "user-secret-id", "CM-2049", 9, "Pase Mensual Musculación",
      starts, ends, MembershipStatus.Active);

    var response = MembershipResponse.From(membership);

    Assert.Equal("MB-2049-1", response.Id);
    Assert.Equal("Pase Mensual Musculación", response.ProductName);
    Assert.Equal(starts, response.StartsAtUtc);
    Assert.Equal(ends, response.EndsAtUtc);
  }

  [Fact]
  public void Response_does_not_expose_user_or_order_identifiers()
  {
    var exposed = typeof(MembershipResponse).GetProperties().Select(property => property.Name).ToArray();

    Assert.DoesNotContain("UserId", exposed);
    Assert.DoesNotContain("OrderId", exposed);
    Assert.DoesNotContain("ProductId", exposed);
  }
}
