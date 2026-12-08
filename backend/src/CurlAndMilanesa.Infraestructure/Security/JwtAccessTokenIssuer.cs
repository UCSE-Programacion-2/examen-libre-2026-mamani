using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Domain.Users;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CurlAndMilanesa.Infrastructure.Security;

/// <summary>Emite tokens JWT firmados para usuarios autenticados.</summary>
public sealed class JwtAccessTokenIssuer(IOptions<JwtOptions> options, AuthPolicy policy, IClock clock) : IAccessTokenIssuer
{
  /// <summary>Emite un token de acceso con identidad, rol y vencimiento.</summary>
  public AccessToken Issue(User user)
  {
    var settings = options.Value;
    var expires = clock.UtcNow.Add(policy.AccessTokenLifetime);
    var claims = new[]
    {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Name, user.Name),
            new Claim(ClaimTypes.Role, user.Role.ToString().ToLowerInvariant()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
    var credentials = new SigningCredentials(
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)), SecurityAlgorithms.HmacSha256);
    var token = new JwtSecurityToken(settings.Issuer, settings.Audience, claims,
        expires: expires.UtcDateTime, signingCredentials: credentials);
    return new AccessToken(new JwtSecurityTokenHandler().WriteToken(token), expires);
  }
}
