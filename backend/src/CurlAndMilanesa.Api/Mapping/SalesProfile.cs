using AutoMapper;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Application.Contracts;

namespace CurlAndMilanesa.Api.Mapping;

/// <summary>Configura el contrato de indicadores de ventas.</summary>
public sealed class SalesProfile : Profile
{
  /// <summary>Define el mapeo explícito del resumen.</summary>
  public SalesProfile()
  {
    CreateMap<SalesSummary, SalesSummaryResponse>().ConstructUsing(sales => new SalesSummaryResponse(
        sales.TotalSales, sales.OrderCount, sales.PendingCount, sales.ComboCount, sales.AverageTicket,
        sales.Bestsellers.Select(bestSeller => new BestsellerResponse(bestSeller.ProductId,
        bestSeller.Name, bestSeller.Quantity)).ToArray())).ForAllMembers(options => options.Ignore());
  }
}
