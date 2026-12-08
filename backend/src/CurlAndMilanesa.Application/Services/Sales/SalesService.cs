using CurlAndMilanesa.Application.Abstractions;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Domain.Orders;

namespace CurlAndMilanesa.Application.Services.Sales;

/// <summary>Resumen de ventas para el backoffice: KPIs y productos más vendidos.</summary>
public sealed class SalesService(IOrderRepository orders)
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

    var totalSales = allOrders.Sum(order => (long)order.Total);

    var count = allOrders.Count;

    var bestsellers = allOrders.SelectMany(order => order.Items)
        .GroupBy(item => item.ProductId)
        .Select(group => new Bestseller(group.Key, group.First().Name, group.Sum(item => item.Quantity)))
        .OrderByDescending(item => item.Quantity)
        .Take(Math.Clamp(bestsellersLimit, 1, 20))
        .ToArray();

    return new SalesSummary(totalSales, count, allOrders.Count(order => order.Status == OrderStatus.Ready),
        allOrders.Count(order => order.HasCombo),
        count == 0 ? 0 : Math.Round((decimal)totalSales / count, MidpointRounding.AwayFromZero), bestsellers);
  }
}
