using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Domain.Orders;

namespace CurlAndMilanesa.Application.Services.Sales;

/// <summary>Resumen de ventas para el backoffice: KPIs y productos más vendidos.</summary>
public sealed class SalesService(IOrderRepository orders, IClock clock)
{
  /// <summary>Recorre todos los pedidos por páginas y calcula KPIs y más vendidos (límite 1..20).</summary>
  public async Task<SalesSummary> SummaryAsync(int bestsellersLimit, CancellationToken ct)
  {
    const int pageSize = 100;
    var allOrders = new List<Order>();
    var page = 1;

    while (true)
    {
      var result = await orders.ListAsync(new OrderQuery(null, null, null, page, pageSize), ct);
      allOrders.AddRange(result.Items);
      if (result.Items.Count == 0 || (long)page * pageSize >= result.TotalCount)
      {
        break;
      }
      page++;
    }

    var now = clock.UtcNow;
    var start = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);
    var end = start.AddMonths(1);
    var monthlyOrders = allOrders.Where(order => order.CreatedAtUtc >= start && order.CreatedAtUtc < end
        && order.Status != OrderStatus.Cancelled).ToArray();

    var totalSales = monthlyOrders.Sum(order => (long)order.Total);

    var count = monthlyOrders.Length;

    var bestsellers = monthlyOrders.SelectMany(order => order.Items)
        .GroupBy(item => item.ProductId)
        .Select(group => new Bestseller(group.Key, group.First().Name, group.Sum(item => item.Quantity)))
        .OrderByDescending(item => item.Quantity)
        .Take(Math.Clamp(bestsellersLimit, 1, 20))
        .ToArray();

    return new SalesSummary(totalSales, count, monthlyOrders.Count(order => order.Status == OrderStatus.Ready),
        monthlyOrders.Count(order => order.HasCombo),
        count == 0 ? 0 : Math.Round((decimal)totalSales / count, MidpointRounding.AwayFromZero), bestsellers);
  }
}
