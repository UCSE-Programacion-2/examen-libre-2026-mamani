namespace CurlAndMilanesa.Application.Exceptions
{
  /// <summary>Indica que el cambio de estado del pedido no está permitido.</summary>
  public sealed class InvalidOrderStatusTransitionException()
                     : ApplicationException("INVALID_STATUS_TRANSITION", "La transición de estado no es válida.");

}
