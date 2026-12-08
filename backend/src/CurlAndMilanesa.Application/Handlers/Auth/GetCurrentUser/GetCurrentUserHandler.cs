using CurlAndMilanesa.Application.Services.Auth;
using CurlAndMilanesa.Domain.Users;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Auth.GetCurrentUser;

/// <summary>Mediador de MediatR para el caso de uso GetCurrentUserQuery. Delega la lógica en el servicio de aplicación.</summary>
public sealed class GetCurrentUserHandler(AuthService auth) : IRequestHandler<GetCurrentUserQuery, User>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<User> Handle(GetCurrentUserQuery request, CancellationToken ct)
  {
    return await auth.GetCurrentUserAsync(request.UserId, ct);
  }
}
