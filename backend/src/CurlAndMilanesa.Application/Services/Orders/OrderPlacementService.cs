using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Exceptions;
using CurlAndMilanesa.Domain.Common;
using CurlAndMilanesa.Domain.Orders;

namespace CurlAndMilanesa.Application.Services.Orders;

/// <summary>Confirma un pedido: valida, descuenta stock por línea de forma atómica y guarda el pedido con precios actuales.</summary>
/// <remarks>
/// No hay transacción multi-documento. Si una línea no tiene stock o falla algo después de descontar, se repone lo ya descontado
/// (compensación). Si el insert se confirma pero reporta error, la compensación podría reponer stock de un pedido que sí existe.
/// </remarks>
public sealed class OrderPlacementService(IProductRepository products, IOrderRepository orders, ISequenceGenerator sequences, IClock clock)
{
  /// <summary>Confirma el carrito. Lanza EmptyCartException, OutOfStockException o NotFoundException según corresponda.</summary>
  public async Task<Order> PlaceAsync(PlaceOrderInput input, CancellationToken ct)
  {
    if (input.Items.Count == 0)
    {
      throw new EmptyCartException();
    }

    if (input.Items.Any(item => item.Quantity <= 0))
    {
      throw new DomainValidationException("VALIDATION_ERROR", "La cantidad debe ser mayor a cero.");
    }

    // Un mismo producto repetido en el carrito se suma en una sola línea.
    var quantities = input.Items.GroupBy(item => item.ProductId)
        .Select(group => new ProductQuantity(group.Key, group.Sum(item => item.Quantity))).ToArray();

    var lines = new List<OrderItem>();
    foreach (var quantity in quantities)
    {
      var product = await products.GetByIdAsync(quantity.ProductId, ct)
          ?? throw new NotFoundException("Product", quantity.ProductId.ToString());
      lines.Add(new OrderItem(product.Id, product.Name, product.Price, quantity.Quantity, product.Rubro));
    }

    PersonName.Normalize(input.CustomerName);
    EmailAddress.Normalize(input.CustomerEmail);

    var decremented = new List<OrderItem>();
    try
    {
      foreach (var line in lines)
      {
        if (!await products.TryDecrementStockAsync(line.ProductId, line.Quantity, ct))
        {
          var current = await products.GetByIdAsync(line.ProductId, ct);
          throw new OutOfStockException(line.ProductId, current?.Stock ?? 0);
        }
        decremented.Add(line);
      }

      var id = $"CM-{await sequences.NextAsync("orders", ct)}";

      var order = Order.Create(id, input.UserId, input.CustomerName ?? string.Empty,
          input.CustomerEmail ?? string.Empty, lines, clock.UtcNow);
      await orders.InsertAsync(order, ct);
      return order;
    }
    catch (Exception original)
    {
      await RestoreAsync(decremented, original, products);
      throw;
    }
  }


  /// <summary>Repone el stock de las líneas ya descontadas. Usa CancellationToken.None: la compensación no debe cancelarse a mitad.</summary>
  private static async Task RestoreAsync(List<OrderItem> decremented, Exception original, IProductRepository products)
  {
    var restoreFailures = new List<Exception>();
    foreach (var previous in decremented)
    {
      try
      {
        await products.RestoreStockAsync(previous.ProductId, previous.Quantity, CancellationToken.None);
      }
      catch (Exception failure)
      {
        restoreFailures.Add(failure);
      }
    }

    if (restoreFailures.Count > 0)
    {
      // Se conservan los fallos de compensación sin sustituir la excepción original.
      original.Data["StockRestoreFailures"] = new AggregateException(restoreFailures);
    }
  }
}
