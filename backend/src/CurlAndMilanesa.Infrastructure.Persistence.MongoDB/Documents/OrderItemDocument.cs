using CurlAndMilanesa.Domain.Products;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>Línea de producto almacenada dentro de un pedido.</summary>
internal sealed class OrderItemDocument
{
  /// <summary>Identificador del producto comprado.</summary>
  public int ProductId { get; set; }

  /// <summary>Nombre del producto al comprar.</summary>
  public string Name { get; set; } = "";

  /// <summary>Precio unitario al comprar, en pesos argentinos.</summary>
  public int UnitPrice { get; set; }

  /// <summary>Cantidad de unidades compradas.</summary>
  public int Quantity { get; set; }

  /// <summary>Rubro del producto al comprar.</summary>
  public Rubro Rubro { get; set; }
}
