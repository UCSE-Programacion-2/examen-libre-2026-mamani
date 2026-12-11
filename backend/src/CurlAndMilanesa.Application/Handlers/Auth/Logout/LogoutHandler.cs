using CurlAndMilanesa.Application.Services.Auth;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Auth.Logout;

/// <summary>Mediador de MediatR para el caso de uso LogoutCommand. Delega la lógica en el servicio de aplicación.</summary>
public sealed class LogoutHandler(AuthService auth) : IRequestHandler<LogoutCommand, Unit>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<Unit> Handle(LogoutCommand request, CancellationToken ct)
  {
    await auth.LogoutAsync(request.RawRefreshToken, request.AccessTokenId, request.AccessTokenExpiresAtUtc, ct);
    return Unit.Value;
  }
}
