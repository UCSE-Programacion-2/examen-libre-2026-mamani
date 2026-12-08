using System.Threading.RateLimiting;

namespace CurlAndMilanesa.Api.Extensions;
/// <summary>Configura los límites de solicitudes por dirección IP.</summary>
public static class ApiRateLimitingExtensions
{
  /// <summary>Agrega límites globales y específicos de autenticación.</summary>
  public static IServiceCollection AddApiRateLimiting(this IServiceCollection services)
  {
    services.AddRateLimiter(options =>
    {
      options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
      options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
          RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ =>
              new FixedWindowRateLimiterOptions { PermitLimit = 120, Window = TimeSpan.FromMinutes(1) }));
      options.AddPolicy("auth", context =>
          RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ =>
              new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
    });
    return services;
  }
}
