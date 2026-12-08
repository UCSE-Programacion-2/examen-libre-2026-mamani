using AutoMapper;
using MediatR;
using CurlAndMilanesa.Application.Handlers.Auth.Register;
using CurlAndMilanesa.Application.Handlers.Auth.Login;
using CurlAndMilanesa.Application.Handlers.Auth.RefreshTokens;
using CurlAndMilanesa.Application.Handlers.Auth.Logout;
using CurlAndMilanesa.Application.Handlers.Auth.GetCurrentUser;
using System.Security.Claims;
using FluentValidation;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Application.Contracts;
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

  /// <summary>Registra una cuenta.</summary>
  [HttpPost("register")]
  public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
  {
    await registerValidator.ValidateAndThrowAsync(request, ct);
    var result = await mediator.Send(new RegisterCommand(new RegisterInput(request.Name, request.Email, request.Password)), ct);
    return Created("/api/auth/me", mapper.Map<AuthResponse>(result));
  }


  /// <summary>Inicia una sesión.</summary>
  [HttpPost("login")]
  public async Task<AuthResponse> Login(LoginRequest request, CancellationToken ct)
  {
    await loginValidator.ValidateAndThrowAsync(request, ct);
    return mapper.Map<AuthResponse>(await mediator.Send(new LoginCommand(new LoginInput(request.Email, request.Password)), ct));
  }


  /// <summary>Renueva una sesión.</summary>
  [HttpPost("refresh")]
  public async Task<AuthResponse> Refresh(RefreshRequest request, CancellationToken ct)
  {
    await refreshValidator.ValidateAndThrowAsync(request, ct);
    return mapper.Map<AuthResponse>(await mediator.Send(new RefreshTokensCommand(request.RefreshToken), ct));
  }


  /// <summary>Cierra una sesión.</summary>
  [HttpPost("logout")]
  public async Task<IActionResult> Logout(LogoutRequest request, CancellationToken ct)
  {
    await logoutValidator.ValidateAndThrowAsync(request, ct);
    await mediator.Send(new LogoutCommand(request.RefreshToken), ct);
    return NoContent();
  }


  /// <summary>Obtiene la cuenta autenticada.</summary>
  [HttpGet("me")]
  [Authorize]
  public async Task<MeResponse> Me(CancellationToken ct) =>
                                mapper.Map<MeResponse>(await mediator.Send(new GetCurrentUserQuery(User.FindFirstValue("sub")!), ct));
}
