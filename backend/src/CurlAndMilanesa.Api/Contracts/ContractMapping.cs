using CurlAndMilanesa.Application.Common;

namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Convierte resultados paginados al contrato HTTP.</summary>
public static class ContractMapping
{
    /// <summary>Proyecta los elementos preservando los datos de paginación.</summary>
    public static PagedResponse<TResult> Map<T, TResult>(this PagedResult<T> p, Func<T, TResult> map)
                                => new(p.Items.Select(map).ToArray(), p.Page, p.PageSize, p.TotalCount, p.TotalPages);
}
