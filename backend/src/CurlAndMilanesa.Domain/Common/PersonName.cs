using System;
using System.Collections.Generic;
using System.Text;

namespace CurlAndMilanesa.Domain.Common
{
  /// <summary>Valida y normaliza nombres.</summary>
  public static class PersonName
  {
    public static string Normalize(string? value)
    {
      var name = value?.Trim();
      return name is null || name.Length < 3
          ? throw new DomainValidationException("NAME_INVALID", "El nombre debe tener al menos 3 caracteres.") : name;
    }
  }
}
