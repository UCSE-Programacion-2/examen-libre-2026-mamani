using CurlAndMilanesa.Domain.Users;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Auth.GetCurrentUser;

/// <summary>Representa la solicitud GetCurrentUser.</summary>
public sealed record GetCurrentUserQuery(string UserId) : IRequest<User>;
