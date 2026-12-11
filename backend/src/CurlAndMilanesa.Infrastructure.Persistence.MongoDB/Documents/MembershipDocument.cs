using CurlAndMilanesa.Domain.Memberships;
using MongoDB.Bson.Serialization.Attributes;

namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;

internal sealed class MembershipDocument : AuditableDocument
{
  [BsonId] public string Id { get; set; } = "";
  public string UserId { get; set; } = "";
  public string OrderId { get; set; } = "";
  public int ProductId { get; set; }
  public string ProductName { get; set; } = "";
  public DateTime StartsAtUtc { get; set; }
  public DateTime EndsAtUtc { get; set; }
  public MembershipStatus Status { get; set; }
}
