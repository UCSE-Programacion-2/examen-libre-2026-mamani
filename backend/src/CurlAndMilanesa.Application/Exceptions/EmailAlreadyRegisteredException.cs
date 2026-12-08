namespace CurlAndMilanesa.Application.Exceptions
{
  /// <summary>Indica que el correo ya pertenece a una cuenta.</summary>
  public sealed class EmailAlreadyRegisteredException()
                      : ApplicationException("EMAIL_TAKEN", "El correo ya está registrado.");

}
