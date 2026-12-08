using CurlAndMilanesa.Application.Services.Auth;
using CurlAndMilanesa.Application.Contracts;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Auth.Login;

/// <summary>Mediador de MediatR para el caso de uso LoginCommand. Delega la lógica en el servicio de aplicación.</summary>
public sealed class LoginHandler(AuthService auth) : IRequestHandler<LoginCommand, LoginResult>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<LoginResult> Handle(LoginCommand request, CancellationToken ct)
  {
    return await auth.LoginAsync(request.Input, ct);
  }
}
