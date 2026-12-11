using CurlAndMilanesa.Api.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace CurlAndMilanesa.Api.Controllers;

/// <summary>Expone el estado del servicio para verificación rápida desde el frontend y herramientas.</summary>
[ApiController]
[Route("api/health")]
public sealed class HealthController(IConfiguration configuration) : ControllerBase
{
  /// <summary>Devuelve el estado del servicio y el token configurado en <c>Health:Token</c>.</summary>
  /// <response code="200">Servicio operativo.</response>
  [HttpGet]
  [AllowAnonymous]
  [ProducesResponseType(typeof(HealthResponse), StatusCodes.Status200OK)]
  public IActionResult Get() => Ok(new HealthResponse("ok", "curl_y_milanesa", configuration["Health:Token"] ?? string.Empty));
}
