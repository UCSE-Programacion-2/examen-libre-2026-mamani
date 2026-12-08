namespace CurlAndMilanesa.Domain.Common
{
  /// <summary>Representa una infracción de las reglas del dominio.</summary>
  public sealed class DomainValidationException(string code, string message) : Exception(message)
  {
    /// <summary>Obtiene el código del error.</summary>
    public string Code { get; } = code;
  }
}
