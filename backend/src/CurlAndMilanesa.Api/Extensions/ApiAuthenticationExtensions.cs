using System.Security.Claims;
using System.Text;
using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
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
        OnTokenValidated = async context =>
            {
              // El emisor usa el URI estándar de rol sin mapeo automático de claims.
              if (context.Principal?.Identity is ClaimsIdentity identity)
                foreach (var claim in identity.FindAll(ClaimTypes.Role).ToArray())
                  identity.AddClaim(new Claim("role", claim.Value));

              // Logout revoca el access token por jti: un token revocado se rechaza aunque no haya vencido.
              var tokenId = context.Principal?.FindFirstValue("jti");
              if (!string.IsNullOrEmpty(tokenId) && await context.HttpContext.RequestServices.GetRequiredService<IRevokedAccessTokenRepository>()
                      .IsRevokedAsync(tokenId, context.HttpContext.RequestAborted))
                context.Fail("El access token fue revocado.");
            }
      };
    });
    services.AddAuthorization(options => options.AddPolicy("AdminOnly", policy => policy.RequireRole("admin")));
    return services;
  }
}
