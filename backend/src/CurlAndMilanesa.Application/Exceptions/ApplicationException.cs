namespace CurlAndMilanesa.Application.Exceptions;

/// <summary>Representa un error de un caso de uso con su código.</summary>
public abstract class ApplicationException(string code, string message) : Exception(message)
{
  /// <summary>Obtiene el código del error.</summary>
  public string Code { get; } = code;

}
