using CurlAndMilanesa.Api.Contracts;
using FluentValidation;

namespace CurlAndMilanesa.Api.Validation;

/// <summary>Valida la forma de OrderItemRequest.</summary>
public sealed class OrderItemRequestValidator : AbstractValidator<OrderItemRequest>
{
  /// <summary>Configura las reglas de validación aplicables.</summary>
  public OrderItemRequestValidator()
  {
    RuleFor(orderItem => orderItem.ProductId).GreaterThan(0);
    RuleFor(orderItem => orderItem.Quantity).InclusiveBetween(1, 100);
  }
}
