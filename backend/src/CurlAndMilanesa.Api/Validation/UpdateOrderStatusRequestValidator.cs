using CurlAndMilanesa.Api.Contracts;
using FluentValidation;

namespace CurlAndMilanesa.Api.Validation;

/// <summary>Valida la forma de UpdateOrderStatusRequest.</summary>
public sealed class UpdateOrderStatusRequestValidator : AbstractValidator<UpdateOrderStatusRequest>
{
  /// <summary>Configura las reglas de validación aplicables.</summary>
  public UpdateOrderStatusRequestValidator() => RuleFor(orderStatus => orderStatus.Status)
      .NotEmpty().WithMessage("El estado no es válido.");
}
