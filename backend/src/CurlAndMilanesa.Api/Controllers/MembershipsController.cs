using System.Security.Claims;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Application.Services.Memberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurlAndMilanesa.Api.Controllers;

[ApiController]
[Route("api/memberships")]
[Authorize]
public sealed class MembershipsController(MembershipService memberships) : ControllerBase
{
  [HttpGet("active")]
  public async Task<IActionResult> Active(CancellationToken ct)
  {
    var userId = User.FindFirstValue("sub");
    if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
    var membership = await memberships.GetActiveAsync(userId, ct);
    return membership is null ? NoContent() : Ok(MembershipResponse.From(membership));
  }
}
