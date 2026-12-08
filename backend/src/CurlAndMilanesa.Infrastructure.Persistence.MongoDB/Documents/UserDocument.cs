using CurlAndMilanesa.Domain.Users;
using MongoDB.Bson.Serialization.Attributes;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>Cuenta almacenada en la colección users.</summary>
internal sealed class UserDocument : AuditableDocument
{
  /// <summary>Nombre del usuario.</summary>
  /// <summary>Identificador de la cuenta.</summary>
  [BsonId] public string Id { get; set; } = "";

  public string Name { get; set; } = "";

  /// <summary>Correo de la cuenta.</summary>
  public string Email { get; set; } = "";

  /// <summary>Hash de la contraseña.</summary>
  public string PasswordHash { get; set; } = "";

  /// <summary>Rol de autorización del usuario.</summary>
  public UserRole Role { get; set; }

  /// <summary>Cantidad de ingresos fallidos.</summary>
  public int FailedLogins { get; set; }

  /// <summary>Fin del bloqueo de ingreso en UTC, si existe.</summary>
  public DateTime? LockedUntilUtc { get; set; }
}
