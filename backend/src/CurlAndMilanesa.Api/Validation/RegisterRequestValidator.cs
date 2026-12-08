using CurlAndMilanesa.Api.Contracts;
using FluentValidation;

namespace CurlAndMilanesa.Api.Validation;

/// <summary>Valida la forma de RegisterRequest.</summary>
public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
  /// <summary>Configura las reglas de validación aplicables.</summary>
  public RegisterRequestValidator()
  {
    RuleFor(register => register.Name).NotEmpty().WithMessage("El nombre debe tener al menos 3 caracteres.");
    RuleFor(register => register.Email).Cascade(CascadeMode.Stop)
        .NotEmpty().WithMessage("Ingresá un correo válido.")
        .EmailAddress().WithMessage("Ingresá un correo válido.");
    RuleFor(register => register.Password)
        .NotEmpty()
        .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres.")
        .Must(password => password is null || System.Text.Encoding.UTF8.GetByteCount(password) <= 72).WithMessage("La contraseña no puede superar 72 bytes.");
  }
}
