using CurlAndMilanesa.Api.Contracts;
using FluentValidation;

namespace CurlAndMilanesa.Api.Validation;

/// <summary>Valida la forma de CreateProductRequest.</summary>
public sealed class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
  /// <summary>Configura las reglas de validación aplicables.</summary>
  public CreateProductRequestValidator()
  {
    RuleFor(product => product.Name).NotEmpty().WithMessage("El nombre debe tener al menos 3 caracteres.");
    RuleFor(product => product.Category).NotEmpty().WithMessage("La categoría no es válida.");
    RuleFor(product => product.Rubro).NotEmpty().WithMessage("El rubro no es válido.");
  }
}
