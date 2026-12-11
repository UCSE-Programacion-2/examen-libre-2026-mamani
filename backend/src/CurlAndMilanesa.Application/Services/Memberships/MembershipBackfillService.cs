using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Domain.Memberships;
using CurlAndMilanesa.Domain.Orders;
using CurlAndMilanesa.Domain.Products;

namespace CurlAndMilanesa.Application.Services.Memberships;

/// <summary>
/// Crea las membresías de pedidos anteriores a la feature. Reproduce la regla de OrderPlacementService (mismos ids y vencimientos).
/// Es idempotente: un pedido que ya tiene membresías se omite. Cada pedido se escribe en su propia transacción.
/// </summary>
/// <remarks>
/// Limitación: el tipo de pase (Mensual o Semanal) se toma del producto con su valor actual, no del momento de la compra.
/// Si un producto cambió de tipo después de la venta, la membresía retroactiva usa el tipo nuevo.
/// </remarks>
public sealed class MembershipBackfillService(IOrderRepository orders, IProductRepository products, IMembershipRepository memberships, IUnitOfWork unitOfWork)
{
  private const int PageSize = 100;

  /// <summary>Recorre todos los pedidos. Con dryRun=true solo informa; con dryRun=false crea las membresías faltantes.</summary>
  public async Task<MembershipBackfillResult> RunAsync(bool dryRun, CancellationToken ct)
  {
    var scanned = 0;
    var ordersMissing = 0;
    var toCreate = 0;
    var created = 0;

    for (var page = 1; ; page++)
    {
      var batch = await orders.ListAsync(new OrderQuery(null, null, null, page, PageSize), ct);
      foreach (var order in batch.Items)
      {
        scanned++;
        if (order.UserId is null || order.Status == OrderStatus.Cancelled) continue;

        var plan = await PlanAsync(order, ct);
        if (plan.Count == 0 || await memberships.ExistsForOrderAsync(order.Id, ct)) continue;

        ordersMissing++;
        var pending = plan.Sum(entry => entry.Quantity);
        toCreate += pending;
        if (dryRun) continue;

        created += await unitOfWork.ExecuteAsync(transactionCt => InsertAsync(order, plan, transactionCt), ct);
      }

      if (batch.Items.Count < PageSize) break;
    }

    return new MembershipBackfillResult(dryRun, scanned, ordersMissing, toCreate, created);
  }

  /// <summary>Líneas del pedido que generan membresía, con la cantidad de pases.</summary>
  private async Task<List<(Product Product, int Quantity)>> PlanAsync(Order order, CancellationToken ct)
  {
    var plan = new List<(Product Product, int Quantity)>();
    foreach (var item in order.Items)
    {
      var product = await products.GetByIdAsync(item.ProductId, ct);
      if (product is not null && MembershipRules.IsMembershipPass(product.Category, product.Rubro, product.PorcionOTipo))
        plan.Add((product, item.Quantity));
    }
    return plan;
  }

  /// <summary>Inserta las membresías de un pedido con la numeración de la confirmación original.</summary>
  private async Task<int> InsertAsync(Order order, List<(Product Product, int Quantity)> plan, CancellationToken ct)
  {
    var number = 0;
    foreach (var (product, quantity) in plan)
    {
      var ends = MembershipRules.EndsAtUtc(product.PorcionOTipo, order.CreatedAtUtc)!.Value;
      for (var i = 0; i < quantity; i++)
      {
        await memberships.InsertAsync(new Membership($"MB-{order.Id[3..]}-{++number}", order.UserId!, order.Id,
            product.Id, product.Name, order.CreatedAtUtc, ends, MembershipStatus.Active), ct);
      }
    }
    return number;
  }
}

/// <summary>Resumen de una corrida de backfill de membresías.</summary>
public sealed record MembershipBackfillResult(bool DryRun, int OrdersScanned, int OrdersWithMembershipsMissing, int MembershipsToCreate, int MembershipsCreated);
