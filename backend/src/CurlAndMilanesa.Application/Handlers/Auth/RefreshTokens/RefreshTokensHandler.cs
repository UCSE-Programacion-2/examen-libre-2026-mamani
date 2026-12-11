using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Services.Auth;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Auth.RefreshTokens;

/// <summary>Mediador de MediatR para el caso de uso RefreshTokensCommand. Delega la lógica en el servicio de aplicación.</summary>
public sealed class RefreshTokensHandler(AuthService auth) : IRequestHandler<RefreshTokensCommand, LoginResult>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<LoginResult> Handle(RefreshTokensCommand request, CancellationToken ct)
  {
    return await auth.RefreshAsync(request.RawRefreshToken, ct);
  }
}
