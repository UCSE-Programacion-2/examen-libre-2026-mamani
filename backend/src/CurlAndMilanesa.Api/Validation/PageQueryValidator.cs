using FluentValidation;

namespace CurlAndMilanesa.Api.Validation;

/// <summary>Valida la paginación común de los listados: página desde 1 y tamaño entre 1 y 100.</summary>
public sealed class PageQueryValidator : AbstractValidator<PageQuery>
{
  /// <summary>Configura las reglas de paginación.</summary>
  public PageQueryValidator()
  {
    RuleFor(pageQuery => pageQuery.Page).GreaterThanOrEqualTo(1)
        .WithMessage("La página debe ser mayor o igual a 1.");
    RuleFor(pageQuery => pageQuery.PageSize).InclusiveBetween(1, 100)
        .WithMessage("El tamaño de página debe estar entre 1 y 100.");
  }
}
