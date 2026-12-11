using CurlAndMilanesa.Application.Services.Memberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurlAndMilanesa.Api.Controllers.Admin;

/// <summary>Operaciones administrativas sobre membresías.</summary>
[ApiController]
[Route("api/admin/memberships")]
[Authorize(Policy = "AdminOnly")]
public sealed class AdminMembershipsController(MembershipBackfillService backfill) : ControllerBase
{
  /// <summary>Crea las membresías de pedidos anteriores a la feature. Por defecto solo informa (dryRun=true).</summary>
  /// <remarks>Idempotente: los pedidos que ya tienen membresías se omiten. Cada pedido se escribe en una transacción.</remarks>
  /// <response code="200">Resumen de la corrida.</response>
  /// <response code="401">Falta el token o es inválido.</response>
  /// <response code="403">La cuenta no es administradora.</response>
  [HttpPost("backfill")]
  [ProducesResponseType(typeof(MembershipBackfillResult), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  public Task<MembershipBackfillResult> Backfill([FromQuery] bool dryRun = true, CancellationToken ct = default) =>
      backfill.RunAsync(dryRun, ct);
}
