using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Exceptions;
using CurlAndMilanesa.Domain.Common;
using CurlAndMilanesa.Domain.Users;

namespace CurlAndMilanesa.Application.Services.Auth;

/// <summary>Registro, ingreso, rotación de refresh tokens, cierre de sesión y consulta del usuario actual.</summary>
public sealed class AuthService(IUserRepository users, IRefreshTokenRepository refreshTokens, IPasswordHasher passwordHasher,
                                IAccessTokenIssuer accessTokenIssuer, IRefreshTokenFactory refreshTokenFactory, IClock clock,
                                AuthPolicy policy, IRevokedAccessTokenRepository revokedAccessTokens)
{

  /// <summary>Crea una cuenta de cliente y devuelve sus tokens. Falla si el correo ya existe o la clave es corta.</summary>
  public async Task<LoginResult> RegisterAsync(RegisterInput input, CancellationToken ct)
  {
    if (input.Password is null || input.Password.Length < 8)
    {
      throw new DomainValidationException("VALIDATION_ERROR", "La contraseña debe tener al menos 8 caracteres.");
    }

    var user = User.Create(Guid.NewGuid().ToString(), input.Name, input.Email,
        passwordHasher.Hash(input.Password), UserRole.Client);

    if (await users.GetByEmailAsync(user.Email, ct) is not null)
    {
      throw new EmailAlreadyRegisteredException();
    }

    await users.InsertAsync(user, ct);

    return new LoginResult(user, await IssueTokensAsync(user, ct));
  }

  /// <summary>Verifica credenciales. Cuenta bloqueada por fallos repetidos lanza AccountLockedException.</summary>
  /// <remarks>Correo inexistente y clave incorrecta devuelven el mismo error para no revelar qué correos existen.</remarks>
  public async Task<LoginResult> LoginAsync(LoginInput input, CancellationToken ct)
  {
    var user = await users.GetByEmailAsync(input.Email?.Trim().ToLowerInvariant() ?? string.Empty, ct)
        ?? throw new InvalidCredentialsException();

    var now = clock.UtcNow;

    if (user.LockedUntilUtc > now)
    {
      throw new AccountLockedException(user.RetryAfterSeconds(now));
    }

    if (!passwordHasher.Verify(input.Password, user.PasswordHash))
    {
      user.RegisterFailedLogin(now);
      await users.ReplaceAsync(user, ct);
      throw new InvalidCredentialsException();
    }

    user.ResetFailedLogins();

    await users.ReplaceAsync(user, ct);

    return new LoginResult(user, await IssueTokensAsync(user, ct));
  }


  /// <summary>Rota el refresh token: el anterior queda revocado y se emite un par nuevo.</summary>
  public async Task<LoginResult> RefreshAsync(string rawRefreshToken, CancellationToken ct)
  {
    var token = await refreshTokens.GetByHashAsync(refreshTokenFactory.HashToken(rawRefreshToken), ct);

    var now = clock.UtcNow;
    if (token is null || !token.IsActive(now))
    {
      throw new InvalidRefreshTokenException();
    }

    token.Revoke(now);

    await refreshTokens.ReplaceAsync(token, ct);

    var user = await users.GetByIdAsync(token.UserId, ct) ?? throw new NotFoundException("User", token.UserId);

    return new LoginResult(user, await IssueTokensAsync(user, ct));
  }

  /// <summary>Revoca el refresh token. Un token desconocido o ya inactivo no es error (logout idempotente).</summary>
  public async Task LogoutAsync(string rawRefreshToken, string? accessTokenId, DateTimeOffset? accessTokenExpiresAtUtc, CancellationToken ct)
  {
    var token = await refreshTokens.GetByHashAsync(refreshTokenFactory.HashToken(rawRefreshToken), ct);

    var now = clock.UtcNow;

    if (token is not null && token.IsActive(now))
    {
      token.Revoke(now);

      await refreshTokens.ReplaceAsync(token, ct);
    }

    // El access token es un JWT sin estado: se revoca por jti hasta su vencimiento para que deje de valer ya.
    if (accessTokenId is not null && accessTokenExpiresAtUtc is { } accessExpires && accessExpires > now)
    {
      await revokedAccessTokens.RevokeAsync(accessTokenId, accessExpires, ct);
    }
  }

  /// <summary>Devuelve el usuario autenticado o lanza NotFoundException si ya no existe.</summary>
  public async Task<User> GetCurrentUserAsync(string userId, CancellationToken ct) =>
      await users.GetByIdAsync(userId, ct) ?? throw new NotFoundException("User", userId);


  /// <summary>Emite un access token y un refresh token nuevo, y guarda solo el hash del refresh.</summary>
  private async Task<TokenPair> IssueTokensAsync(User user, CancellationToken ct)
  {
    var access = accessTokenIssuer.Issue(user);
    var refresh = refreshTokenFactory.Create();
    var expiresAt = clock.UtcNow.Add(policy.RefreshTokenLifetime);

    await refreshTokens.InsertAsync(new RefreshToken(refresh.TokenHash, user.Id, expiresAt), ct);

    return new TokenPair(access.Token, access.ExpiresAtUtc, refresh.RawToken, expiresAt);
  }
}
