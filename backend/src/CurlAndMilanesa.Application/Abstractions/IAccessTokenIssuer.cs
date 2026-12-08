using CurlAndMilanesa.Domain.Users;

namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Define la emisión de tokens de acceso para usuarios.</summary>
public interface IAccessTokenIssuer
{
    /// <summary>Emite un token de acceso para la cuenta indicada.</summary>
    AccessToken Issue(User user);
}
