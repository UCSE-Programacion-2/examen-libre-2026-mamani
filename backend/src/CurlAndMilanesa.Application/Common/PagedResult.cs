namespace CurlAndMilanesa.Application.Common
{

  /// <summary>Contiene una página de resultados y sus datos de paginación.</summary>
  public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, long TotalCount)
  {
    /// <summary>Calcula la cantidad total de páginas.</summary>
    public long TotalPages => PageSize > 0 ? TotalCount / PageSize + (TotalCount % PageSize == 0 ? 0 : 1) : 0;
  }
}
