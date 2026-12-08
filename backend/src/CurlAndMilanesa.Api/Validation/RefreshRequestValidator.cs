using CurlAndMilanesa.Api.Contracts;
using FluentValidation;

namespace CurlAndMilanesa.Api.Validation;

/// <summary>Valida la forma de RefreshRequest.</summary>
public sealed class RefreshRequestValidator : AbstractValidator<RefreshRequest>
{
  /// <summary>Configura las reglas de validación aplicables.</summary>
  public RefreshRequestValidator() => RuleFor(refresh => refresh.RefreshToken).NotEmpty();
}
