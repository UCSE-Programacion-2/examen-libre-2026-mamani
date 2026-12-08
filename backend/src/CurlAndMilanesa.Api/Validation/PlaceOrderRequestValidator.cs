using CurlAndMilanesa.Api.Contracts;
using FluentValidation;

namespace CurlAndMilanesa.Api.Validation;

/// <summary>Valida la forma de PlaceOrderRequest.</summary>
public sealed class PlaceOrderRequestValidator : AbstractValidator<PlaceOrderRequest>
{
  /// <summary>Configura las reglas de validación aplicables.</summary>
  public PlaceOrderRequestValidator(IValidator<OrderItemRequest> itemValidator)
  {
    RuleFor(placeOrder => placeOrder.Items).NotNull();
    RuleForEach(placeOrder => placeOrder.Items).NotNull().SetValidator(itemValidator);
  }
}
