using AutoMapper;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Application.Handlers.Sales.GetSalesSummary;
using MediatR;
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
  /// <param name="limitBestsellers">Cantidad de productos más vendidos a incluir.</param>
  /// <param name="ct">Token de cancelación de la solicitud.</param>
  /// <response code="200">Indicadores de ventas.</response>
  /// <response code="401">Falta el token o es inválido.</response>
  /// <response code="403">La cuenta no es administradora.</response>
  [HttpGet("summary")]
  [ProducesResponseType(typeof(SalesSummaryResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  public async Task<SalesSummaryResponse> Summary([FromQuery] int limitBestsellers = 4, CancellationToken ct = default) =>
                                          mapper.Map<SalesSummaryResponse>(await mediator.Send(new GetSalesSummaryQuery(limitBestsellers), ct));
}
