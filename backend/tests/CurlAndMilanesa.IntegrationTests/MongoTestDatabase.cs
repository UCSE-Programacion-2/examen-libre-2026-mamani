using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Domain.Products;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;

namespace CurlAndMilanesa.IntegrationTests;

/// <summary>Base de datos aislada por prueba dentro de un replica set real. Se elimina al terminar.</summary>
public sealed class MongoTestDatabase : IDisposable
{
  private const string ConnectionStringVariable = "TEST_MONGODB_CONNECTION_STRING";

  public MongoTestDatabase()
  {
    var connectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable)
        ?? throw new InvalidOperationException(
            $"Falta la variable {ConnectionStringVariable}. Apuntala a un replica set de prueba, por ejemplo mongodb://127.0.0.1:27027/?directConnection=true.");

    DatabaseName = $"cm_test_{Guid.NewGuid():N}";
    var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
    {
      ["MongoDb:ConnectionString"] = connectionString,
      ["MongoDb:DatabaseName"] = DatabaseName,
    }).Build();

    Services = new ServiceCollection();
    Services.AddSingleton<IClock>(new FixedClock(new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.Zero)));
    Services.AddMongoPersistence(configuration);
    Services.AddScoped<CurlAndMilanesa.Application.Services.Orders.OrderPlacementService>();
    Services.AddScoped<CurlAndMilanesa.Application.Services.Orders.OrderStatusService>();
    Services.AddScoped<CurlAndMilanesa.Application.Services.Memberships.MembershipBackfillService>();
    Provider = Services.BuildServiceProvider();
    Database = Provider.GetRequiredService<IMongoClient>().GetDatabase(DatabaseName);
  }

  public string DatabaseName { get; }
  public IServiceProvider Provider { get; }
  public IServiceCollection Services { get; }
  public IMongoDatabase Database { get; }

  /// <summary>Crea el contador de pedidos (normalmente lo hace el arranque) y un producto de gimnasio con stock.</summary>
  public async Task SeedAsync(int productStock)
  {
    await Database.GetCollection<BsonDocument>("counters").InsertOneAsync(new BsonDocument { { "_id", "orders" }, { "value", 0L } });
    var product = Product.Create(9, "Pase Mensual Musculación", 25000, ProductCategory.GimnasioPases, Rubro.Gimnasio,
        "Acceso a la sala de musculación durante un mes.", "", 0, 0, "Mensual", productStock);
    await Provider.GetRequiredService<IProductRepository>().InsertAsync(product, CancellationToken.None);
  }

  public void Dispose()
  {
    var client = Provider.GetRequiredService<IMongoClient>();
    client.DropDatabase(DatabaseName);
    (Provider as IDisposable)?.Dispose();
  }

  private sealed class FixedClock(DateTimeOffset now) : IClock
  {
    public DateTimeOffset UtcNow { get; } = now;
  }
}
