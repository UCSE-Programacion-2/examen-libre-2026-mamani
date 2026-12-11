using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Exceptions;
using CurlAndMilanesa.Application.Services.Memberships;
using CurlAndMilanesa.Domain.Common;
using CurlAndMilanesa.Domain.Memberships;
using CurlAndMilanesa.Domain.Orders;
using CurlAndMilanesa.Domain.Products;

namespace CurlAndMilanesa.Application.Services.Orders;

/// <summary>Confirma un pedido: valida, descuenta stock, guarda el pedido con precios actuales y crea sus membresías.</summary>
/// <remarks>
/// Stock, pedido y membresías se escriben dentro de una única unidad de trabajo. Si cualquier paso falla,
/// la transacción se revierte completa y no queda stock descontado ni pedidos o membresías a medias.
/// </remarks>
public sealed class OrderPlacementService(IProductRepository products, IOrderRepository orders, ISequenceGenerator sequences, IClock clock,
                                          IMembershipRepository memberships, IUnitOfWork unitOfWork)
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
    var membershipProducts = new List<(Product Product, int Quantity)>();
    foreach (var quantity in quantities)
    {
      var product = await products.GetByIdAsync(quantity.ProductId, ct)
          ?? throw new NotFoundException("Product", quantity.ProductId.ToString());
      lines.Add(new OrderItem(product.Id, product.Name, product.Price, quantity.Quantity, product.Rubro));
      if (MembershipRules.IsMembershipPass(product.Category, product.Rubro, product.PorcionOTipo))
        membershipProducts.Add((product, quantity.Quantity));
    }

    PersonName.Normalize(input.CustomerName);
    EmailAddress.Normalize(input.CustomerEmail);

    return await unitOfWork.ExecuteAsync(async transactionCt =>
    {
      foreach (var line in lines)
      {
        if (!await products.TryDecrementStockAsync(line.ProductId, line.Quantity, transactionCt))
        {
          var current = await products.GetByIdAsync(line.ProductId, transactionCt);
          throw new OutOfStockException(line.ProductId, current?.Stock ?? 0);
        }
      }

      var id = $"CM-{await sequences.NextAsync("orders", transactionCt)}";

      var order = Order.Create(id, input.UserId, input.CustomerName ?? string.Empty,
          input.CustomerEmail ?? string.Empty, lines, clock.UtcNow);
      await orders.InsertAsync(order, transactionCt);

      if (order.UserId is not null)
      {
        var number = 0;
        foreach (var (product, quantity) in membershipProducts)
        {
          var ends = MembershipRules.EndsAtUtc(product.PorcionOTipo, order.CreatedAtUtc)!.Value;
          for (var i = 0; i < quantity; i++)
            await memberships.InsertAsync(new Membership($"MB-{order.Id[3..]}-{++number}", order.UserId, order.Id,
              product.Id, product.Name, order.CreatedAtUtc, ends, MembershipStatus.Active), transactionCt);
        }
      }

      return order;
    }, ct);
  }
}
