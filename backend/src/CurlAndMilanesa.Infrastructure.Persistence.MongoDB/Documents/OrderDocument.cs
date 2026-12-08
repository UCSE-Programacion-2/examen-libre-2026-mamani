using CurlAndMilanesa.Domain.Orders;
using MongoDB.Bson.Serialization.Attributes;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>Pedido almacenado en la colección orders.</summary>
internal sealed class OrderDocument : AuditableDocument
{
  /// <summary>Identificador del cliente registrado, o nulo para invitados.</summary>
  /// <summary>Identificador del pedido.</summary>
  [BsonId] public string Id { get; set; } = "";
  public string? UserId { get; set; }

  /// <summary>Nombre del cliente al confirmar el pedido.</summary>
  public string CustomerName { get; set; } = "";

  /// <summary>Correo del cliente.</summary>
  public string Email { get; set; } = "";

  /// <summary>Líneas de productos comprados.</summary>
  public List<OrderItemDocument> Items { get; set; } = [];

  /// <summary>Indica si el pedido reúne las condiciones del combo.</summary>
  public bool HasCombo { get; set; }

  /// <summary>Estado actual del pedido.</summary>
  public OrderStatus Status { get; set; }
}
