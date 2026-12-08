namespace CurlAndMilanesa.Application.Exceptions
{
  /// <summary>Indica que no se puede confirmar un carrito vacío.</summary>
  public sealed class EmptyCartException()
                      : ApplicationException("EMPTY_CART", "El carrito está vacío.");
}
