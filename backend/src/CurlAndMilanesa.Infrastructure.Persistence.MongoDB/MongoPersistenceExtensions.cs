using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Health;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Options;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Repositories;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Sequences;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Startup;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;

namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB;

public static class MongoPersistenceExtensions
{
  private static readonly object ConventionLock = new();
  private static bool conventionsRegistered;


  /// <summary>Configura el cliente, repositorios e inicialización de MongoDB.</summary>
  public static IServiceCollection AddMongoPersistence(this IServiceCollection services, IConfiguration configuration)
  {
    lock (ConventionLock)
    {
      if (!conventionsRegistered)
      {
        ConventionRegistry.Register("CurlAndMilanesa", new ConventionPack
        { new CamelCaseElementNameConvention(), new EnumRepresentationConvention(BsonType.String) }, _ => true);
        conventionsRegistered = true;
      }
    }
    services.AddOptions<MongoDbOptions>().Bind(configuration.GetSection(MongoDbOptions.SectionName)).ValidateDataAnnotations().ValidateOnStart();
    services.AddSingleton<IMongoClient>(sp => new MongoClient(sp.GetRequiredService<IOptions<MongoDbOptions>>().Value.ConnectionString));
    services.AddSingleton(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(sp.GetRequiredService<IOptions<MongoDbOptions>>().Value.DatabaseName));
    services.AddSingleton<IProductRepository, ProductRepository>();
    services.AddSingleton<IOrderRepository, OrderRepository>();
    services.AddSingleton<IMembershipRepository, MembershipRepository>();
    services.AddSingleton<IUserRepository, UserRepository>();
    services.AddSingleton<IRefreshTokenRepository, RefreshTokenRepository>();
    services.AddSingleton<IRevokedAccessTokenRepository, RevokedAccessTokenRepository>();
    services.AddSingleton<ISequenceGenerator, MongoSequenceGenerator>();
    services.AddSingleton<IUnitOfWork, MongoUnitOfWork>();
    services.AddHostedService<MongoStartupInitializer>();
    services.AddMongoHealthCheck();

    return services;
  }


  /// <summary>Agrega la comprobación de disponibilidad de MongoDB.</summary>
  public static IServiceCollection AddMongoHealthCheck(this IServiceCollection services)
  {
    services.AddHealthChecks().AddCheck<MongoHealthCheck>("mongodb");
    return services;
  }
}
