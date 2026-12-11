using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Auth.Logout;

/// <summary>Representa la solicitud Logout.</summary>
/// <summary>Revoca el refresh token y, si se informa, el access token actual (por su jti hasta su vencimiento).</summary>
public sealed record LogoutCommand(string RawRefreshToken, string? AccessTokenId = null, DateTimeOffset? AccessTokenExpiresAtUtc = null) : IRequest<Unit>;
