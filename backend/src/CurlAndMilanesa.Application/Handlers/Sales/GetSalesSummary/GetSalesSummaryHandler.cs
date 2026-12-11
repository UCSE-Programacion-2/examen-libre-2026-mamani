using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Services.Sales;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Sales.GetSalesSummary;

/// <summary>Mediador de MediatR para el caso de uso GetSalesSummaryQuery. Delega la lógica en el servicio de aplicación.</summary>
public sealed class GetSalesSummaryHandler(SalesService sales) : IRequestHandler<GetSalesSummaryQuery, SalesSummary>
{
  /// <summary>Procesa la solicitud delegando en el servicio.</summary>
  public async Task<SalesSummary> Handle(GetSalesSummaryQuery request, CancellationToken ct)
  {
    return await sales.SummaryAsync(request.BestsellersLimit, ct);
  }
}
