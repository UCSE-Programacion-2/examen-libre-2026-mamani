using CurlAndMilanesa.Domain.Users;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Mappers;

/// <summary>Convierte usuarios entre dominio y persistencia.</summary>
internal static class UserMapper
{
  /// <summary>Rehidrata un usuario desde su documento.</summary>
  public static User ToDomain(UserDocument userDocument) => User.Restore(userDocument.Id, userDocument.Name, userDocument.Email,
                                                                         userDocument.PasswordHash, userDocument.Role, userDocument.FailedLogins,
                                                                         userDocument.LockedUntilUtc is { } date ? new DateTimeOffset(date, TimeSpan.Zero) : null);


  /// <summary>Convierte un usuario en documento persistible.</summary>
  public static UserDocument ToDocument(User user) => new()
  {
    Id = user.Id,
    Name = user.Name,
    Email = user.Email,
    PasswordHash = user.PasswordHash,
    Role = user.Role,
    FailedLogins = user.FailedLogins,
    LockedUntilUtc = user.LockedUntilUtc?.UtcDateTime
  };
}
