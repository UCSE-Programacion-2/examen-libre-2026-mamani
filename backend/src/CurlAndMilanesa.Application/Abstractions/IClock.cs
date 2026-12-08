namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Proporciona la hora actual para los casos de uso.</summary>
public interface IClock
{
  /// <summary>Obtiene la fecha y hora actuales en UTC.</summary>
  DateTimeOffset UtcNow { get; }
}
