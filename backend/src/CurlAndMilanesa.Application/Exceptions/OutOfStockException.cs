namespace CurlAndMilanesa.Application.Exceptions
{
  /// <summary>Indica que no hay existencias suficientes para un producto.</summary>
  public sealed class OutOfStockException(int productId, int available)
                      : ApplicationException("OUT_OF_STOCK", "Esos productos ya no tienen stock disponible.")
  {
    public int ProductId { get; } = productId;
    public int Available { get; } = available;
  }
}
