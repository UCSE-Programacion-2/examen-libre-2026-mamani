using MongoDB.Driver;

namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Sessions;

/// <summary>Sesión de la transacción en curso, visible para los repositorios del mismo flujo asíncrono.</summary>
internal static class MongoSessionContext
{
  private static readonly AsyncLocal<IClientSessionHandle?> current = new();

  /// <summary>Sesión activa, o null si la operación no forma parte de una transacción.</summary>
  public static IClientSessionHandle? Current
  {
    get => current.Value;
    set => current.Value = value;
  }
}
