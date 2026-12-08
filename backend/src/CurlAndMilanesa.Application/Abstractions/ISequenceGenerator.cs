namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Define la obtención de valores consecutivos por secuencia.</summary>
public interface ISequenceGenerator
{
  /// <summary>Obtiene el próximo valor de una secuencia.</summary>
  Task<long> NextAsync(string name, CancellationToken ct);
}
