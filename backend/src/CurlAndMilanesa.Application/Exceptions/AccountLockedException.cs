namespace CurlAndMilanesa.Application.Exceptions
{

  /// <summary>Indica que la cuenta está temporalmente bloqueada.</summary>
  public sealed class AccountLockedException(int retryAfterSeconds)
                      : ApplicationException("LOCKED", "Demasiados intentos. Esperá para volver a intentar.")
  {
    /// <summary>Obtiene los segundos que deben transcurrir antes de reintentar.</summary>
    public int RetryAfterSeconds { get; } = retryAfterSeconds;

  }
}
