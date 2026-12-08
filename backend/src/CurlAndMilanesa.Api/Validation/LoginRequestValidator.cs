using CurlAndMilanesa.Api.Contracts;
using FluentValidation;

namespace CurlAndMilanesa.Api.Validation;

/// <summary>Valida la forma de LoginRequest.</summary>
public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
  /// <summary>Configura las reglas de validación aplicables.</summary>
  public LoginRequestValidator()
  {
    RuleFor(login => login.Email).Cascade(CascadeMode.Stop)
        .NotEmpty().WithMessage("Ingresá un correo válido.")
        .EmailAddress().WithMessage("Ingresá un correo válido.");
    RuleFor(login => login.Password).NotEmpty();
  }
}
