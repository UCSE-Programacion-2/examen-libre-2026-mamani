namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>Campos de auditoría compartidos por documentos persistidos.</summary>
internal abstract class AuditableDocument
{
  /// <summary>Fecha de creación en UTC.</summary>
  public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
  /// <summary>Fecha de última actualización en UTC.</summary>
  public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
