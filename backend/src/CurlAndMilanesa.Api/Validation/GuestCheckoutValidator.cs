using CurlAndMilanesa.Api.Contracts;
using FluentValidation;

namespace CurlAndMilanesa.Api.Validation;

/// <summary>Valida la forma de GuestCheckout.</summary>
public sealed class GuestCheckoutValidator : AbstractValidator<PlaceOrderRequest>
{
  /// <summary>Configura las reglas de validación aplicables.</summary>
  public GuestCheckoutValidator()
  {
    RuleFor(guest => guest.CustomerName).NotEmpty().WithMessage("El nombre debe tener al menos 3 caracteres.");
    RuleFor(guest => guest.CustomerEmail).NotEmpty().WithMessage("Ingresá un correo válido.");
  }
}
