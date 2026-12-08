using CurlAndMilanesa.Application.Services.Auth;
using CurlAndMilanesa.Application.Contracts;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Auth.Register;

/// <summary>Mediador de MediatR para el caso de uso RegisterCommand. Delega la lógica en el servicio de aplicación.</summary>
public sealed class RegisterHandler(AuthService auth) : IRequestHandler<RegisterCommand, LoginResult>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<LoginResult> Handle(RegisterCommand request, CancellationToken ct)
  {
    return await auth.RegisterAsync(request.Input, ct);
  }
}
