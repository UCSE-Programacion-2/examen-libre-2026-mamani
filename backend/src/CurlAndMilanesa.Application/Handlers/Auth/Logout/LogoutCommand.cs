using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Auth.Logout;

/// <summary>Representa la solicitud Logout.</summary>
public sealed record LogoutCommand(string RawRefreshToken) : IRequest<Unit>;
