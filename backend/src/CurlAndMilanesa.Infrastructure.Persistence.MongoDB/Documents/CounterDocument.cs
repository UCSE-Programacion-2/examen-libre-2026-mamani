using MongoDB.Bson.Serialization.Attributes;

namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>Secuencia almacenada en la colección counters.</summary>
internal sealed class CounterDocument
{
  /// <summary>Nombre de la secuencia.</summary>
  [BsonId]
  public string Id { get; set; } = string.Empty;
  /// <summary>Último valor asignado a la secuencia.</summary>
  public long Value { get; set; }
}
