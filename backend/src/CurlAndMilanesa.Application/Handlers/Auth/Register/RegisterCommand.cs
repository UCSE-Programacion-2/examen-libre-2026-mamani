using CurlAndMilanesa.Application.Contracts;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Auth.Register;

/// <summary>Representa la solicitud Register.</summary>
public sealed record RegisterCommand(RegisterInput Input) : IRequest<LoginResult>;
