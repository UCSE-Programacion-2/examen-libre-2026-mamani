using System.Threading.RateLimiting;
using Microsoft.Extensions.Configuration;

namespace CurlAndMilanesa.Api.Extensions;
/// <summary>Configura los límites de solicitudes por dirección IP.</summary>
public static class ApiRateLimitingExtensions
{
  /// <summary>Límite por defecto de la política auth (solicitudes por minuto por IP).</summary>
  public const int DefaultAuthPermitLimit = 10;

  /// <summary>Límite global por defecto (solicitudes por minuto por IP).</summary>
  public const int DefaultGlobalPermitLimit = 120;

  /// <summary>Agrega límites globales y específicos de autenticación. <c>RateLimiting:AuthPermitLimit</c> y <c>RateLimiting:GlobalPermitLimit</c> los ajustan por entorno.</summary>
  public static IServiceCollection AddApiRateLimiting(this IServiceCollection services, IConfiguration configuration)
  {
    var authPermitLimit = configuration.GetValue("RateLimiting:AuthPermitLimit", DefaultAuthPermitLimit);
    var globalPermitLimit = configuration.GetValue("RateLimiting:GlobalPermitLimit", DefaultGlobalPermitLimit);

    services.AddRateLimiter(options =>
    {
      options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
      options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
          RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ =>
              new FixedWindowRateLimiterOptions { PermitLimit = globalPermitLimit, Window = TimeSpan.FromMinutes(1) }));
      options.AddPolicy("auth", context =>
          RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ =>
              new FixedWindowRateLimiterOptions { PermitLimit = authPermitLimit, Window = TimeSpan.FromMinutes(1) }));
    });
    return services;
  }
}
