namespace CurlAndMilanesa.Application.Abstractions;

/// <summary>Ejecuta un caso de uso como una unidad atómica: si el trabajo falla, todas sus escrituras se revierten.</summary>
public interface IUnitOfWork
{
  /// <summary>Corre <paramref name="work"/> dentro de una transacción y devuelve su resultado.</summary>
  Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken ct);
}
