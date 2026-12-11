using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Services.Memberships;
using CurlAndMilanesa.Application.Services.Orders;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace CurlAndMilanesa.IntegrationTests;

public sealed class MembershipBackfillTests : IDisposable
{
  private readonly MongoTestDatabase database = new();

  public void Dispose() => database.Dispose();

  private IServiceProvider Scope() => database.Provider.CreateScope().ServiceProvider;

  private async Task<long> CountMembershipsAsync() =>
      await database.Database.GetCollection<BsonDocument>("memberships").CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty);

  /// <summary>Simula pedidos previos a la feature: se confirma el pedido y luego se borran sus membresías.</summary>
  private async Task PlaceOrdersWithoutMembershipsAsync()
  {
    await database.SeedAsync(productStock: 50);
    await Scope().GetRequiredService<OrderPlacementService>()
        .PlaceAsync(new PlaceOrderInput([new ProductQuantity(9, 1)], "Mateo Quispe", "mateo@example.com", "user-1"), CancellationToken.None);
    await database.Database.GetCollection<BsonDocument>("memberships").DeleteManyAsync(FilterDefinition<BsonDocument>.Empty);
  }

  [Fact]
  public async Task Dry_run_reports_missing_memberships_and_creates_none()
  {
    await PlaceOrdersWithoutMembershipsAsync();

    var result = await Scope().GetRequiredService<MembershipBackfillService>().RunAsync(dryRun: true, CancellationToken.None);

    Assert.True(result.DryRun);
    Assert.Equal(1, result.OrdersWithMembershipsMissing);
    Assert.Equal(1, result.MembershipsToCreate);
    Assert.Equal(0, result.MembershipsCreated);
    Assert.Equal(0, await CountMembershipsAsync());
  }

  [Fact]
  public async Task Real_run_creates_memberships_with_placement_ids_and_end_dates()
  {
    await PlaceOrdersWithoutMembershipsAsync();

    var result = await Scope().GetRequiredService<MembershipBackfillService>().RunAsync(dryRun: false, CancellationToken.None);

    Assert.Equal(1, result.MembershipsCreated);
    var stored = await database.Database.GetCollection<BsonDocument>("memberships").Find(FilterDefinition<BsonDocument>.Empty).FirstAsync();
    Assert.Equal("MB-1-1", stored["_id"].AsString);
    Assert.Equal(new DateTimeOffset(2027, 1, 10, 12, 0, 0, TimeSpan.Zero).UtcDateTime, stored["endsAtUtc"].ToUniversalTime());
  }

  [Fact]
  public async Task Running_twice_creates_nothing_the_second_time()
  {
    await PlaceOrdersWithoutMembershipsAsync();
    var backfill = Scope().GetRequiredService<MembershipBackfillService>();
    await backfill.RunAsync(dryRun: false, CancellationToken.None);

    var second = await backfill.RunAsync(dryRun: false, CancellationToken.None);

    Assert.Equal(0, second.OrdersWithMembershipsMissing);
    Assert.Equal(0, second.MembershipsCreated);
    Assert.Equal(1, await CountMembershipsAsync());
  }

  [Fact]
  public async Task Guest_and_cancelled_orders_are_skipped()
  {
    await database.SeedAsync(productStock: 50);
    var placement = Scope().GetRequiredService<OrderPlacementService>();
    await placement.PlaceAsync(new PlaceOrderInput([new ProductQuantity(9, 1)], "Invitado", "invitado@example.com"), CancellationToken.None);
    await database.Database.GetCollection<BsonDocument>("memberships").DeleteManyAsync(FilterDefinition<BsonDocument>.Empty);

    var result = await Scope().GetRequiredService<MembershipBackfillService>().RunAsync(dryRun: false, CancellationToken.None);

    Assert.Equal(0, result.MembershipsToCreate);
    Assert.Equal(0, await CountMembershipsAsync());
  }
}
