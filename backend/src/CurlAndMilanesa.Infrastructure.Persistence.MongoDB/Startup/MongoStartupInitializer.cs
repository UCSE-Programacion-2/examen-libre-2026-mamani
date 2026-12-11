using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Domain.Common;
using CurlAndMilanesa.Domain.Users;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Mappers;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Seeding;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Startup;

/// <summary>Inicializa índices y datos configurados al iniciar.</summary>
internal sealed class MongoStartupInitializer(IMongoDatabase db, IConfiguration configuration, IPasswordHasher hasher,
                                              IUserRepository users, ILogger<MongoStartupInitializer> logger) : IHostedService
{
  /// <summary>Prepara índices, contadores y datos iniciales configurados.</summary>
  public async Task StartAsync(CancellationToken cancellationToken)
  {
    var usersCollection = db.GetCollection<UserDocument>("users");
    var tokens = db.GetCollection<RefreshTokenDocument>("refresh_tokens");
    var orders = db.GetCollection<OrderDocument>("orders");
    var memberships = db.GetCollection<MembershipDocument>("memberships");
    var products = db.GetCollection<ProductDocument>("products")
  ;
    await usersCollection.Indexes.CreateOneAsync(new CreateIndexModel<UserDocument>(Builders<UserDocument>.IndexKeys.Ascending(userDocument => userDocument.Email), new CreateIndexOptions { Unique = true }), cancellationToken: cancellationToken);

    // El índice TTL elimina tokens vencidos sin una tarea de limpieza propia.

    await tokens.Indexes.CreateManyAsync([new(Builders<RefreshTokenDocument>.IndexKeys.Ascending(refreshTokenDocument => refreshTokenDocument.TokenHash),
                                                                                                new CreateIndexOptions { Unique = true }), new(Builders<RefreshTokenDocument>
                                                                                      .IndexKeys.Ascending(refreshTokenDocument => refreshTokenDocument.ExpiresAtUtc),
                                                                                                          new CreateIndexOptions { ExpireAfter = TimeSpan.Zero })], cancellationToken);


    // TTL: MongoDB borra cada access token revocado al vencer, así la lista no crece sin límite.
    await db.GetCollection<RevokedAccessTokenDocument>("revoked_access_tokens").Indexes.CreateOneAsync(
        new CreateIndexModel<RevokedAccessTokenDocument>(Builders<RevokedAccessTokenDocument>.IndexKeys.Ascending(revokedAccessTokenDocument => revokedAccessTokenDocument.ExpiresAtUtc),
            new CreateIndexOptions { ExpireAfter = TimeSpan.Zero }), cancellationToken: cancellationToken);

    await orders.Indexes.CreateManyAsync([new(Builders<OrderDocument>.IndexKeys.Descending(OrderDocument => OrderDocument.CreatedAtUtc)), new(Builders<OrderDocument>
                                                                                .IndexKeys.Ascending(OrderDocument => OrderDocument.Status)), new(Builders<OrderDocument>
                                                                                .IndexKeys.Ascending(OrderDocument => OrderDocument.Email)), new(Builders<OrderDocument>
                                                                                .IndexKeys.Ascending(OrderDocument => OrderDocument.UserId))], cancellationToken);

    await memberships.Indexes.CreateManyAsync([new(Builders<MembershipDocument>.IndexKeys.Ascending(membershipDocument => membershipDocument.UserId)),
      new(Builders<MembershipDocument>.IndexKeys.Ascending(membershipDocument => membershipDocument.Status))], cancellationToken);

    await products.Indexes.CreateManyAsync([new(Builders<ProductDocument>.IndexKeys.Ascending(ProductDocument => ProductDocument.Rubro)), new(Builders<ProductDocument>
                                                                         .IndexKeys.Ascending(ProductDocument => ProductDocument.Category))], cancellationToken);

    var counters = db.GetCollection<CounterDocument>("counters");

    // El primer pedido usa 1; el contador conserva su valor si ya existe.
    foreach (var (name, value) in new[] { ("products", 12L), ("orders", 0L) })

      await counters.UpdateOneAsync(counterDocument => counterDocument.Id == name, Builders<CounterDocument>.Update.SetOnInsert(counterDocument => counterDocument.Value, value), new UpdateOptions { IsUpsert = true }, cancellationToken);

    var email = configuration["Bootstrap:AdminEmail"];

    var password = configuration["Bootstrap:AdminPassword"];

    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
      logger.LogWarning("Admin bootstrap configuration is missing; skipping.");

    else if (!await usersCollection.Find(userDocument => userDocument.Role == UserRole.Admin).AnyAsync(cancellationToken))
    {
      await users.InsertAsync(User.Create(Guid.NewGuid().ToString(), "Administrador", EmailAddress.Normalize(email), hasher.Hash(password), UserRole.Admin), cancellationToken);

      logger.LogInformation("Initial administrator created.");
    }

    if (bool.TryParse(configuration["Catalog:SeedOnStartup"], out var seed) && seed && !await products.Find(FilterDefinition<ProductDocument>.Empty).AnyAsync(cancellationToken))
    {
      await products.InsertManyAsync(CatalogSeedData.Create().Select(ProductMapper.ToDocument), cancellationToken: cancellationToken);
      logger.LogInformation("Initial catalog seeded.");
    }

  }

  /// <summary>Finaliza la participación del inicializador en el ciclo de vida.</summary>
  public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
