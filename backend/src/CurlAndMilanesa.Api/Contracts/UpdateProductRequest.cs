namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Datos solicitados para actualizar un producto.</summary>
public sealed record UpdateProductRequest(string Name, int Price, string Category, string Rubro,
                                          string Description, string? Image, int CaloriasAprox, int ProteinasGramos, string PorcionOTipo, int Stock);
