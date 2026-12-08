using AutoMapper;
using MediatR;
using CurlAndMilanesa.Application.Handlers.Sales.GetSalesSummary;
using CurlAndMilanesa.Api.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurlAndMilanesa.Api.Controllers.Admin;

/// <summary>Expone indicadores de ventas.</summary>
[ApiController]
[Route("api/admin/sales")]
[Authorize(Policy = "AdminOnly")]
public sealed class AdminSalesController(IMediator mediator, IMapper mapper) : ControllerBase
{
  /// <summary>Obtiene el resumen de ventas.</summary>
  [HttpGet("summary")]
  public async Task<SalesSummaryResponse> Summary([FromQuery] int limitBestsellers = 4, CancellationToken ct = default) =>
                                          mapper.Map<SalesSummaryResponse>(await mediator.Send(new GetSalesSummaryQuery(limitBestsellers), ct));
}
