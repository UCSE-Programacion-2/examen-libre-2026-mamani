using CurlAndMilanesa.Application.Contracts;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Auth.Login;

/// <summary>Representa la solicitud Login.</summary>
public sealed record LoginCommand(LoginInput Input) : IRequest<LoginResult>;
