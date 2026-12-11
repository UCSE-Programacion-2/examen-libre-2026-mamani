using CurlAndMilanesa.Domain.Common;

namespace CurlAndMilanesa.Domain.Orders;

/// <summary>Representa un pedido con sus importes, cliente y estado.</summary>
public sealed class Order
{
  private sealed record Pricing(int Subtotal, int Discount, int Total, bool HasCombo, int TotalItems);

  private Order(string id, string? userId, string customerName, string email,
                IReadOnlyList<OrderItem> items, DateTimeOffset createdAtUtc, OrderStatus status, Pricing pricing)
  {
    Id = id;
    UserId = userId;
    CustomerName = customerName;
    Email = email;
    Items = items;
    CreatedAtUtc = createdAtUtc;
    Status = status;
    Subtotal = pricing.Subtotal;
    Discount = pricing.Discount;
    Total = pricing.Total;
    HasCombo = pricing.HasCombo;
    TotalItems = pricing.TotalItems;
  }

  /// <summary>Obtiene el identificador.</summary>
  public string Id { get; }
  /// <summary>Obtiene el identificador de la cuenta asociada, si existe.</summary>
  public string? UserId { get; }
  /// <summary>Obtiene el nombre del cliente.</summary>
  public string CustomerName { get; }
  /// <summary>Obtiene el correo del cliente o usuario.</summary>
  public string Email { get; }
  /// <summary>Obtiene las líneas del pedido.</summary>
  public IReadOnlyList<OrderItem> Items { get; }
  /// <summary>Obtiene la fecha de creación en UTC.</summary>
  public DateTimeOffset CreatedAtUtc { get; }
  /// <summary>Obtiene el importe anterior al descuento.</summary>
  public int Subtotal { get; }
  /// <summary>Obtiene el importe descontado.</summary>
  public int Discount { get; }
  /// <summary>Obtiene el importe final.</summary>
  public int Total { get; }
  /// <summary>Indica si se aplicó el combo.</summary>
  public bool HasCombo { get; }
  /// <summary>Obtiene la cantidad total de unidades.</summary>
  public int TotalItems { get; }
  /// <summary>Obtiene el estado actual del pedido.</summary>
  public OrderStatus Status { get; private set; }



  // <summary>Crea un pedido nuevo validando sus líneas y datos del cliente.</summary>
  public static Order Create(string id, string? userId, string customerName,
                             string email, IEnumerable<OrderItem> items, DateTimeOffset createdAtUtc)
  {
    var lines = items.ToArray();
    if (lines.Length == 0 || lines.Any(item => item.Quantity <= 0 || item.UnitPrice <= 0))
    {
      throw new DomainValidationException("INVALID_ORDER", "El pedido debe contener productos válidos.");
    }
    var calculated = CartPricing.Calculate(lines);
    var pricing = new Pricing(calculated.Subtotal, calculated.Discount, calculated.Total, calculated.HasCombo, calculated.TotalItems);

    return new Order(id, userId, PersonName.Normalize(customerName), EmailAddress.Normalize(email),
        Array.AsReadOnly(lines), createdAtUtc, OrderStatus.Preparing, pricing);
  }


  /// <summary>Reconstruye un pedido persistido con su estado y fecha originales.</summary>
  /// <remarks>No revalida el estado inicial porque el pedido ya fue persistido.</remarks>
  public static Order Restore(string id, string? userId, string customerName,
      string email, IEnumerable<OrderItem> items, DateTimeOffset createdAtUtc, OrderStatus status)
  {
    var lines = Array.AsReadOnly(items.ToArray());
    var calculated = CartPricing.Calculate(lines);
    var pricing = new Pricing(calculated.Subtotal, calculated.Discount, calculated.Total, calculated.HasCombo, calculated.TotalItems);

    return new Order(id, userId, customerName, email, lines, createdAtUtc, status, pricing);
  }


  /// <summary>Cambia el estado del pedido si la transición es válida.</summary>
  /// <remarks>Los pedidos retirados o cancelados no admiten más transiciones.</remarks>
  public void ChangeStatus(OrderStatus status)
  {
    if (!Enum.IsDefined(status) || !OrderStatusTransitions.CanTransition(Status, status))
    {
      throw new DomainValidationException("INVALID_STATUS_TRANSITION", "La transición de estado no es válida.");
    }
    Status = status;
  }
}
