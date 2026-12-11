using CurlAndMilanesa.Application.Contracts;
using FluentValidation;

namespace CurlAndMilanesa.Api.Validation;

/// <summary>Valida la forma de ProductFilter.</summary>
public sealed class ProductFilterValidator : AbstractValidator<ProductFilter>
{
  /// <summary>Configura las reglas de validación aplicables.</summary>
  public ProductFilterValidator()
  {
    RuleFor(productFilter => productFilter.MinProteina).GreaterThanOrEqualTo(0);
    RuleFor(productFilter => productFilter.MaxPrecio).GreaterThanOrEqualTo(0);
    RuleFor(productFilter => productFilter.Page).GreaterThanOrEqualTo(1)
        .WithMessage("La página debe ser mayor o igual a 1.");
    RuleFor(productFilter => productFilter.PageSize).InclusiveBetween(1, 100)
        .WithMessage("El tamaño de página debe estar entre 1 y 100.");
  }
}
