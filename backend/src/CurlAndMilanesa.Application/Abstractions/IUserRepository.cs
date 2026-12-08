using CurlAndMilanesa.Domain.Users;

namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Define la persistencia y búsqueda de cuentas.</summary>
public interface IUserRepository
{
  /// <summary>Busca una cuenta por identificador.</summary>
  Task<User?> GetByIdAsync(string id, CancellationToken ct);

  /// <summary>Busca una cuenta por correo.</summary>
  Task<User?> GetByEmailAsync(string email, CancellationToken ct);

  /// <summary>Guarda una cuenta nueva.</summary>
  Task InsertAsync(User user, CancellationToken ct);

  /// <summary>Actualiza una cuenta persistida.</summary>
  Task ReplaceAsync(User user, CancellationToken ct);
}
