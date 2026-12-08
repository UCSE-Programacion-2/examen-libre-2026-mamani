using AutoMapper;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Domain.Users;

namespace CurlAndMilanesa.Api.Mapping;

/// <summary>Configura los contratos de autenticación.</summary>
public sealed class AuthProfile : Profile
{
    /// <summary>Define los mapeos explícitos de usuario y sesión.</summary>
    public AuthProfile()
    {
        CreateMap<User, MeResponse>().ConstructUsing(user => new MeResponse(user.Id, user.Name, user.Email, user.Role.ToString().ToLowerInvariant())).ForAllMembers(options => options.Ignore());
        CreateMap<LoginResult, AuthResponse>().ConstructUsing(auth => new AuthResponse(
            new MeResponse(auth.User.Id, auth.User.Name, auth.User.Email, auth.User.Role.ToString().ToLowerInvariant()),
                                auth.Tokens.AccessToken, auth.Tokens.AccessTokenExpiresAtUtc, auth.Tokens.RefreshToken,
                                auth.Tokens.RefreshTokenExpiresAtUtc)).ForAllMembers(options => options.Ignore());
    }
}
