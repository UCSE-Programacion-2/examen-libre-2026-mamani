using CurlAndMilanesa.Application.Contracts;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Auth.RefreshTokens;

/// <summary>Representa la solicitud RefreshTokens.</summary>
public sealed record RefreshTokensCommand(string RawRefreshToken) : IRequest<LoginResult>;
