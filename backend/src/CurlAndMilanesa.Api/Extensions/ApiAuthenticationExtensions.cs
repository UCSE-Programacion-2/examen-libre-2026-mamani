using System.Security.Claims;
using System.Text;
using CurlAndMilanesa.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace CurlAndMilanesa.Api.Extensions;

/// <summary>Configura autenticación JWT y autorización administrativa.</summary>
public static class ApiAuthenticationExtensions
{
  /// <summary>Agrega la validación de tokens y la política AdminOnly.</summary>
  public static IServiceCollection AddApiAuthentication(this IServiceCollection services, IConfiguration configuration)
  {
    var jwt = configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
    {
      options.MapInboundClaims = false;
      options.TokenValidationParameters = new TokenValidationParameters
      {
        ValidateIssuer = true,
        ValidIssuer = jwt.Issuer,
        ValidateAudience = true,
        ValidAudience = jwt.Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        ValidateLifetime = true,
        RoleClaimType = "role"
      };
      options.Events = new JwtBearerEvents
      {
        OnTokenValidated = context =>
            {
              // El emisor usa el URI estándar de rol sin mapeo automático de claims.
              if (context.Principal?.Identity is ClaimsIdentity identity)
                foreach (var claim in identity.FindAll(ClaimTypes.Role).ToArray())
                  identity.AddClaim(new Claim("role", claim.Value));
              return Task.CompletedTask;
            }
      };
    });
    services.AddAuthorization(options => options.AddPolicy("AdminOnly", policy => policy.RequireRole("admin")));
    return services;
  }
}
