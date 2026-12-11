using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Services.Orders;
using CurlAndMilanesa.Domain.Memberships;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace CurlAndMilanesa.IntegrationTests;

public sealed class OrderTransactionTests : IDisposable
{
  private readonly MongoTestDatabase database = new();

  public void Dispose() => database.Dispose();

  private static PlaceOrderInput GymPassOrder() =>
      new([new ProductQuantity(9, 1)], "Mateo Quispe", "mateo@example.com", "user-1");

  [Fact]
  public async Task Failed_membership_insert_rolls_back_stock_order_and_counter()
  {
    await database.SeedAsync(productStock: 50);
    // Un documento con el mismo _id que generará la membresía hace fallar el insert dentro de la transacción.
    await database.Database.GetCollection<BsonDocument>("memberships").InsertOneAsync(new BsonDocument("_id", "MB-1-1"));
    var placement = database.Provider.CreateScope().ServiceProvider.GetRequiredService<OrderPlacementService>();

    await Assert.ThrowsAnyAsync<Exception>(() => placement.PlaceAsync(GymPassOrder(), CancellationToken.None));

    var product = await database.Provider.GetRequiredService<IProductRepository>().GetByIdAsync(9, CancellationToken.None);
    Assert.Equal(50, product!.Stock);
    Assert.Equal(0, await database.Database.GetCollection<BsonDocument>("orders").CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty));
    var counter = await database.Database.GetCollection<BsonDocument>("counters").Find(new BsonDocument("_id", "orders")).FirstAsync();
    Assert.Equal(0L, counter["value"].ToInt64());
  }

  [Fact]
  public async Task Placing_monthly_gym_pass_creates_one_membership_and_decrements_stock()
  {
    await database.SeedAsync(productStock: 50);
    var placement = database.Provider.CreateScope().ServiceProvider.GetRequiredService<OrderPlacementService>();

    var order = await placement.PlaceAsync(GymPassOrder(), CancellationToken.None);

    Assert.Equal("CM-1", order.Id);
    var product = await database.Provider.GetRequiredService<IProductRepository>().GetByIdAsync(9, CancellationToken.None);
    Assert.Equal(49, product!.Stock);
    var membership = await database.Provider.GetRequiredService<IMembershipRepository>()
        .GetActiveAsync("user-1", new DateTimeOffset(2026, 12, 11, 0, 0, 0, TimeSpan.Zero), CancellationToken.None);
    Assert.NotNull(membership);
    Assert.Equal(MembershipStatus.Active, membership!.Status);
    Assert.Equal(new DateTimeOffset(2027, 1, 10, 12, 0, 0, TimeSpan.Zero), membership.EndsAtUtc);
  }

  [Fact]
  public async Task Cancelling_order_restores_stock_and_cancels_its_memberships()
  {
    await database.SeedAsync(productStock: 50);
    var scope = database.Provider.CreateScope().ServiceProvider;
    await scope.GetRequiredService<OrderPlacementService>().PlaceAsync(GymPassOrder(), CancellationToken.None);

    var cancelled = await scope.GetRequiredService<OrderStatusService>().UpdateStatusAsync("CM-1", "CANCELLED", CancellationToken.None);

    Assert.Equal(Domain.Orders.OrderStatus.Cancelled, cancelled.Status);
    var product = await database.Provider.GetRequiredService<IProductRepository>().GetByIdAsync(9, CancellationToken.None);
    Assert.Equal(50, product!.Stock);
    Assert.Null(await database.Provider.GetRequiredService<IMembershipRepository>()
        .GetActiveAsync("user-1", new DateTimeOffset(2026, 12, 11, 0, 0, 0, TimeSpan.Zero), CancellationToken.None));
  }
}
