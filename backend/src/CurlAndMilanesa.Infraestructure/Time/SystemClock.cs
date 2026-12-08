using CurlAndMilanesa.Application.Abstractions;

namespace CurlAndMilanesa.Infrastructure.Time;

/// <summary>Proporciona la hora UTC del sistema.</summary>
public sealed class SystemClock : IClock
{
  /// <summary>Hora UTC actual del sistema.</summary>
  public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
