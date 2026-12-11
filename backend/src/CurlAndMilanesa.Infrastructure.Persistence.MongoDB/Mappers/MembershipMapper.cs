using CurlAndMilanesa.Domain.Memberships;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;

namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Mappers;

internal static class MembershipMapper
{
  public static Membership ToDomain(MembershipDocument document) =>
    new(document.Id, document.UserId, document.OrderId, document.ProductId, document.ProductName,
      new DateTimeOffset(document.StartsAtUtc, TimeSpan.Zero), new DateTimeOffset(document.EndsAtUtc, TimeSpan.Zero), document.Status);

  public static MembershipDocument ToDocument(Membership membership) => new()
  {
    Id = membership.Id,
    UserId = membership.UserId,
    OrderId = membership.OrderId,
    ProductId = membership.ProductId,
    ProductName = membership.ProductName,
    StartsAtUtc = membership.StartsAtUtc.UtcDateTime,
    EndsAtUtc = membership.EndsAtUtc.UtcDateTime,
    Status = membership.Status
  };
}
