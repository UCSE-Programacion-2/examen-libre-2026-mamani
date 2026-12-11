namespace CurlAndMilanesa.Api.Validation;

/// <summary>Parámetros de paginación de una consulta de listado.</summary>
public sealed record PageQuery(int Page, int PageSize);
