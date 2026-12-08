using CurlAndMilanesa.Api.Contracts;
using FluentValidation;

namespace CurlAndMilanesa.Api.Validation;

/// <summary>Valida la forma de LogoutRequest.</summary>
public sealed class LogoutRequestValidator : AbstractValidator<LogoutRequest>
{
  /// <summary>Configura las reglas de validación aplicables.</summary>
  public LogoutRequestValidator() => RuleFor(logout => logout.RefreshToken).NotEmpty();
}
