using CurlAndMilanesa.Domain.Common;

namespace CurlAndMilanesa.Domain.Users;

/// <summary>Representa una cuenta y su estado de acceso.</summary>
public sealed class User
{
  private User(string id, string name, string email, string passwordHash, UserRole role)
  {
    Id = id;
    Name = name;
    Email = email;
    PasswordHash = passwordHash;
    Role = role;
  }

  /// <summary>Obtiene el identificador.</summary>
  public string Id { get; }
  /// <summary>Obtiene el nombre.</summary>
  public string Name { get; }
  /// <summary>Obtiene el correo del cliente o usuario.</summary>
  public string Email { get; }
  /// <summary>Obtiene el hash de la contraseña.</summary>
  public string PasswordHash { get; }
  /// <summary>Obtiene el rol de la cuenta.</summary>
  public UserRole Role { get; }
  /// <summary>Obtiene la cantidad de intentos fallidos registrados.</summary>
  public int FailedLogins { get; private set; }
  /// <summary>Obtiene el fin del bloqueo en UTC, si existe.</summary>
  public DateTimeOffset? LockedUntilUtc { get; private set; }



  /// <summary>Crea una cuenta con nombre y correo validados.</summary>
  public static User Create(string id, string name, string email, string passwordHash, UserRole role = UserRole.Client)
  {
    var normalizedName = PersonName.Normalize(name);
    var normalizedEmail = EmailAddress.Normalize(email);
    return new User(id, normalizedName, normalizedEmail, passwordHash, role);
  }



  /// <summary>Reconstruye una cuenta persistida con su estado de bloqueo.</summary>
  /// <remarks>No vuelve a validar los datos ya persistidos.</remarks>
  public static User Restore(string id, string name, string email,
                             string passwordHash, UserRole role, int failedLogins, DateTimeOffset? lockedUntilUtc)
  {
    var user = new User(id, name, email, passwordHash, role) { FailedLogins = failedLogins, LockedUntilUtc = lockedUntilUtc };
    return user;
  }



  /// <summary>Registra un intento fallido y aplica el bloqueo cuando corresponde.</summary>
  /// <remarks>Cinco fallos bloquean el acceso durante 60 segundos, como en el frontend.</remarks>
  public void RegisterFailedLogin(DateTimeOffset now)
  {
    if (RetryAfterSeconds(now) > 0)
    {
      return;
    }
    if (LockedUntilUtc is not null)
    {
      ResetFailedLogins();
    }
    FailedLogins++;
    if (FailedLogins >= 5)
    {
      LockedUntilUtc = now.AddSeconds(60);
    }
  }



  /// <summary>Restablece los intentos fallidos y el bloqueo.</summary>
  public void ResetFailedLogins()
  {
    FailedLogins = 0;
    LockedUntilUtc = null;
  }



  /// <summary>Calcula los segundos restantes de bloqueo.</summary>
  public int RetryAfterSeconds(DateTimeOffset now) =>
      LockedUntilUtc is { } until && until > now ? (int)Math.Ceiling((until - now).TotalSeconds) : 0;
}
