using System.Net.Mail;

namespace CurlAndMilanesa.Domain.Common
{
  /// <summary>Valida y normaliza direcciones de correo.</summary>
  public static class EmailAddress
  {
    public static string Normalize(string? value)
    {
      var email = value?.Trim().ToLowerInvariant();
      return email is null || !MailAddress.TryCreate(email, out var address) || address.Address != email
          ? throw new DomainValidationException("EMAIL_INVALID", "Ingresá un correo válido.") : email;
    }
  }
}
