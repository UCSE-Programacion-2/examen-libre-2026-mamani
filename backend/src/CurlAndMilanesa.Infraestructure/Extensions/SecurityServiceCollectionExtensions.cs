using System.Text;
using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Infrastructure.Security;
using CurlAndMilanesa.Infrastructure.Time;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CurlAndMilanesa.Infrastructure.Extensions;

/// <summary>Registra los servicios de seguridad y sus opciones.</summary>
public static class SecurityServiceCollectionExtensions
{
  /// <summary>Configura autenticación, emisión de tokens y reloj.</summary>
  public static IServiceCollection AddSecurityInfrastructure(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddOptions<AuthOptions>()
        .Bind(configuration.GetSection(AuthOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();
    services.AddSingleton(sp =>
    {
      var auth = sp.GetRequiredService<IOptions<AuthOptions>>().Value;
      return new AuthPolicy(TimeSpan.FromDays(auth.RefreshTokenDays), TimeSpan.FromMinutes(auth.AccessTokenMinutes));
    });
    services.AddOptions<JwtOptions>()
        .Bind(configuration.GetSection("Jwt"))
        .Validate(jwtOptions => !string.IsNullOrWhiteSpace(jwtOptions.Issuer), "Jwt:Issuer is required.")
        .Validate(jwtOptions => !string.IsNullOrWhiteSpace(jwtOptions.Audience), "Jwt:Audience is required.")
        .Validate(jwtOptions => !string.IsNullOrWhiteSpace(jwtOptions.SigningKey) && Encoding.UTF8.GetByteCount(jwtOptions.SigningKey) >= 32,
            "Jwt:SigningKey must contain at least 32 UTF-8 bytes.")
        .ValidateOnStart();
    services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
    services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();
    services.AddSingleton<IRefreshTokenFactory, RefreshTokenFactory>();
    services.AddSingleton<IClock, SystemClock>();
    return services;
  }
}
