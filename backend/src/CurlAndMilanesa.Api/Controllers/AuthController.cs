using System.Security.Claims;
using AutoMapper;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Handlers.Auth.GetCurrentUser;
using CurlAndMilanesa.Application.Handlers.Auth.Login;
using CurlAndMilanesa.Application.Handlers.Auth.Logout;
using CurlAndMilanesa.Application.Handlers.Auth.RefreshTokens;
using CurlAndMilanesa.Application.Handlers.Auth.Register;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CurlAndMilanesa.Api.Controllers;

/// <summary>Gestiona el acceso y la sesión de usuarios.</summary>
[ApiController]
[Route("api/auth")]
[EnableRateLimiting("auth")]
public sealed class AuthController(IMediator mediator, IMapper mapper, IValidator<RegisterRequest> registerValidator, IValidator<LoginRequest> loginValidator, IValidator<RefreshRequest> refreshValidator, IValidator<LogoutRequest> logoutValidator) : ControllerBase
{

  /// <summary>Registra una cuenta de cliente y devuelve una sesión iniciada.</summary>
  /// <remarks>El nombre, el correo y la contraseña se validan antes de crear la cuenta. El correo debe ser único.</remarks>
  /// <response code="201">Cuenta creada. Incluye access token y refresh token.</response>
  /// <response code="409">El correo ya está registrado (<c>EMAIL_TAKEN</c>).</response>
  /// <response code="422">Datos inválidos (<c>VALIDATION_ERROR</c>).</response>
  /// <response code="429">Demasiadas solicitudes desde la misma IP.</response>
  [HttpPost("register")]
  [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
  [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
  public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
  {
    await registerValidator.ValidateAndThrowAsync(request, ct);
    var result = await mediator.Send(new RegisterCommand(new RegisterInput(request.Name, request.Email, request.Password)), ct);
    return Created("/api/auth/me", mapper.Map<AuthResponse>(result));
  }


  /// <summary>Inicia una sesión con correo y contraseña.</summary>
  /// <remarks>Si la cuenta está bloqueada, responde 429 con <c>LOCKED</c> y el encabezado <c>Retry-After</c>.</remarks>
  /// <response code="200">Sesión iniciada. Incluye access token y refresh token.</response>
  /// <response code="401">Correo o contraseña incorrectos (<c>INVALID_CREDENTIALS</c>).</response>
  /// <response code="422">Datos inválidos (<c>VALIDATION_ERROR</c>).</response>
  /// <response code="429">Cuenta bloqueada (<c>LOCKED</c>) o demasiadas solicitudes desde la misma IP.</response>
  [HttpPost("login")]
  [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
  [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
  public async Task<AuthResponse> Login(LoginRequest request, CancellationToken ct)
  {
    await loginValidator.ValidateAndThrowAsync(request, ct);
    return mapper.Map<AuthResponse>(await mediator.Send(new LoginCommand(new LoginInput(request.Email, request.Password)), ct));
  }


  /// <summary>Renueva la sesión con un refresh token válido.</summary>
  /// <remarks>Devuelve un nuevo par de tokens.</remarks>
  /// <response code="200">Sesión renovada. Incluye tokens nuevos.</response>
  /// <response code="401">Refresh token inválido o vencido (<c>INVALID_REFRESH_TOKEN</c>).</response>
  /// <response code="422">Datos inválidos (<c>VALIDATION_ERROR</c>).</response>
  /// <response code="429">Demasiadas solicitudes desde la misma IP.</response>
  [HttpPost("refresh")]
  [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
  [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
  public async Task<AuthResponse> Refresh(RefreshRequest request, CancellationToken ct)
  {
    await refreshValidator.ValidateAndThrowAsync(request, ct);
    return mapper.Map<AuthResponse>(await mediator.Send(new RefreshTokensCommand(request.RefreshToken), ct));
  }


  /// <summary>Cierra la sesión revocando el refresh token indicado.</summary>
  /// <response code="204">Sesión cerrada.</response>
  /// <response code="422">Datos inválidos (<c>VALIDATION_ERROR</c>).</response>
  /// <response code="429">Demasiadas solicitudes desde la misma IP.</response>
  [HttpPost("logout")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
  [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
  public async Task<IActionResult> Logout(LogoutRequest request, CancellationToken ct)
  {
    await logoutValidator.ValidateAndThrowAsync(request, ct);
    await mediator.Send(new LogoutCommand(request.RefreshToken), ct);
    return NoContent();
  }


  /// <summary>Devuelve la cuenta del access token actual.</summary>
  /// <remarks>Requiere encabezado <c>Authorization: Bearer &lt;access token&gt;</c>.</remarks>
  /// <response code="200">Datos de la cuenta autenticada.</response>
  /// <response code="401">Falta el token o es inválido.</response>
  /// <response code="404">La cuenta ya no existe (<c>NOT_FOUND</c>).</response>
  [HttpGet("me")]
  [ProducesResponseType(typeof(MeResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  [Authorize]
  public async Task<MeResponse> Me(CancellationToken ct) =>
                                mapper.Map<MeResponse>(await mediator.Send(new GetCurrentUserQuery(User.FindFirstValue("sub")!), ct));
}
