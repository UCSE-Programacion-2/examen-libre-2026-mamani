using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Domain.Memberships;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Mappers;
using MongoDB.Driver;

namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Repositories;

internal sealed class MembershipRepository(IMongoDatabase db)
  : MongoRepository<MembershipDocument>(db.GetCollection<MembershipDocument>("memberships")), IMembershipRepository
{
  public Task InsertAsync(Membership membership, CancellationToken ct) => base.InsertAsync(MembershipMapper.ToDocument(membership), ct);

  public async Task<Membership?> GetActiveAsync(string userId, DateTimeOffset now, CancellationToken ct)
  {
    var document = await Collection.Find(membershipDocument => membershipDocument.UserId == userId && membershipDocument.Status == MembershipStatus.Active && membershipDocument.EndsAtUtc > now.UtcDateTime)
      .SortByDescending(membershipDocument => membershipDocument.EndsAtUtc).FirstOrDefaultAsync(ct);
    return document is null ? null : MembershipMapper.ToDomain(document);
  }

  public async Task CancelByOrderAsync(string orderId, CancellationToken ct) =>
    await Collection.UpdateManyAsync(membershipDocument => membershipDocument.OrderId == orderId && membershipDocument.Status == MembershipStatus.Active,
      Builders<MembershipDocument>.Update.Set(membershipDocument => membershipDocument.Status, MembershipStatus.Cancelled), cancellationToken: ct);
}
