using System.Security.Claims;
using AutoMapper;
using CurlAndMilanesa.Api.Auth;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Exceptions;
using CurlAndMilanesa.Application.Handlers.Auth.GetCurrentUser;
using CurlAndMilanesa.Application.Handlers.Auth.Login;
using CurlAndMilanesa.Application.Handlers.Auth.Logout;
using CurlAndMilanesa.Application.Handlers.Auth.RefreshTokens;
using CurlAndMilanesa.Application.Handlers.Auth.Register;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace CurlAndMilanesa.Api.Controllers;

/// <summary>
/// Gestiona el acceso y la sesión de usuarios. El refresh token viaja en la cookie HttpOnly <c>cm_refresh</c>;
/// el access token viaja en el cuerpo y el cliente lo guarda solo en memoria.
/// </summary>
[ApiController]
[Route("api/auth")]
[EnableRateLimiting("auth")]
public sealed class AuthController(IMediator mediator, IMapper mapper, IValidator<RegisterRequest> registerValidator,
                                   IValidator<LoginRequest> loginValidator, IValidator<RefreshRequest> refreshValidator,
                                   IValidator<LogoutRequest> logoutValidator, IHostEnvironment environment, IConfiguration configuration) : ControllerBase
{
  /// <summary>Registra una cuenta de cliente y devuelve una sesión iniciada.</summary>
  /// <remarks>El nombre, el correo y la contraseña se validan antes de crear la cuenta. El correo debe ser único.</remarks>
  /// <response code="201">Cuenta creada. Access token en el cuerpo; refresh token en cookie HttpOnly.</response>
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
    SetRefreshCookie(result);
    return Created("/api/auth/me", mapper.Map<AuthResponse>(result));
  }

  /// <summary>Inicia una sesión con correo y contraseña.</summary>
  /// <response code="200">Sesión iniciada. Access token en el cuerpo; refresh token en cookie HttpOnly.</response>
  /// <response code="401">Correo o contraseña incorrectos (<c>INVALID_CREDENTIALS</c>).</response>
  /// <response code="422">Datos inválidos (<c>VALIDATION_ERROR</c>).</response>
  /// <response code="429">Cuenta bloqueada (<c>LOCKED</c>) o demasiadas solicitudes desde la misma IP.</response>
  [HttpPost("login")]
  [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
  [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
  public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
  {
    await loginValidator.ValidateAndThrowAsync(request, ct);
    var result = await mediator.Send(new LoginCommand(new LoginInput(request.Email, request.Password)), ct);
    SetRefreshCookie(result);
    return Ok(mapper.Map<AuthResponse>(result));
  }

  /// <summary>Renueva la sesión. Toma el refresh token de la cookie; el cuerpo <c>refreshToken</c> es alternativa para clientes sin cookies.</summary>
  /// <response code="200">Sesión renovada. Rota el refresh token (nueva cookie).</response>
  /// <response code="401">Refresh token ausente, inválido o vencido (<c>INVALID_REFRESH_TOKEN</c>).</response>
  /// <response code="422">Datos inválidos (<c>VALIDATION_ERROR</c>).</response>
  /// <response code="429">Demasiadas solicitudes desde la misma IP.</response>
  [HttpPost("refresh")]
  [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
  [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
  public async Task<IActionResult> Refresh([FromBody] RefreshRequest? request, CancellationToken ct)
  {
    var token = CurrentRefreshToken(request?.RefreshToken);
    if (token is null) throw new InvalidRefreshTokenException();

    await refreshValidator.ValidateAndThrowAsync(new RefreshRequest(token), ct);
    var result = await mediator.Send(new RefreshTokensCommand(token), ct);
    SetRefreshCookie(result);
    return Ok(mapper.Map<AuthResponse>(result));
  }

  /// <summary>Cierra la sesión: revoca el refresh token (cookie o cuerpo) y borra la cookie.</summary>
  /// <response code="204">Sesión cerrada.</response>
  /// <response code="422">Datos inválidos (<c>VALIDATION_ERROR</c>).</response>
  /// <response code="429">Demasiadas solicitudes desde la misma IP.</response>
  [HttpPost("logout")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
  [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
  public async Task<IActionResult> Logout([FromBody] LogoutRequest? request, CancellationToken ct)
  {
    var token = CurrentRefreshToken(request?.RefreshToken);
    if (token is not null) await logoutValidator.ValidateAndThrowAsync(new LogoutRequest(token), ct);

    // El access token actual (si llega válido) se revoca por jti hasta su vencimiento.
    var accessTokenId = User.Identity?.IsAuthenticated == true ? User.FindFirstValue("jti") : null;
    var accessExpiresAtUtc = long.TryParse(User.FindFirstValue("exp"), out var expSeconds)
        ? DateTimeOffset.FromUnixTimeSeconds(expSeconds)
        : (DateTimeOffset?)null;

    if (token is not null || accessTokenId is not null)
      await mediator.Send(new LogoutCommand(token ?? string.Empty, accessTokenId, accessExpiresAtUtc), ct);

    ClearRefreshCookie();
    return NoContent();
  }

  /// <summary>Devuelve la cuenta del access token actual.</summary>
  /// <response code="200">Datos de la cuenta autenticada.</response>
  /// <response code="401">Falta el token o es inválido.</response>
  /// <response code="404">La cuenta ya no existe (<c>NOT_FOUND</c>).</response>
  [HttpGet("me")]
  [Authorize]
  [ProducesResponseType(typeof(MeResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  public async Task<MeResponse> Me(CancellationToken ct) =>
      mapper.Map<MeResponse>(await mediator.Send(new GetCurrentUserQuery(User.FindFirstValue("sub")!), ct));

  /// <summary>Usa el token del cuerpo si viene; si no, el de la cookie. Null si no hay ninguno.</summary>
  private string? CurrentRefreshToken(string? fromBody) =>
      !string.IsNullOrWhiteSpace(fromBody) ? fromBody : Request.Cookies[RefreshCookie.Name] is { Length: > 0 } cookie ? cookie : null;

  /// <summary>Política SameSite configurada (Auth:RefreshCookieSameSite).</summary>
  private SameSiteMode SameSitePolicy => RefreshCookie.ParseSameSite(configuration["Auth:RefreshCookieSameSite"]);

  private void SetRefreshCookie(LoginResult result) =>
      Response.Cookies.Append(RefreshCookie.Name, result.Tokens.RefreshToken,
          RefreshCookie.Options(result.Tokens.RefreshTokenExpiresAtUtc, secure: !environment.IsDevelopment(), sameSite: SameSitePolicy));

  /// <summary>Borra la cookie con la misma ruta y atributos, vencida en el pasado.</summary>
  private void ClearRefreshCookie() =>
      Response.Cookies.Append(RefreshCookie.Name, string.Empty,
          RefreshCookie.Options(DateTimeOffset.UnixEpoch, secure: !environment.IsDevelopment(), sameSite: SameSitePolicy));
}
