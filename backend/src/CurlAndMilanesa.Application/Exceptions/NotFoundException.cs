namespace CurlAndMilanesa.Application.Exceptions
{
  /// <summary>Indica que no se encontró el recurso solicitado.</summary>
  public sealed class NotFoundException(string resource, string id)
                      : ApplicationException("NOT_FOUND", "No se encontró el recurso solicitado.")
  {
    public string Id { get; } = id;
    public string Resource { get; } = resource;
  }
}
