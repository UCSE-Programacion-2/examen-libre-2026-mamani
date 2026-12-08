namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Datos solicitados para crear un producto.</summary>
public sealed record CreateProductRequest(string Name, int Price, string Category, string Rubro, string Description,
                                          string Image, int CaloriasAprox, int ProteinasGramos, string PorcionOTipo, int Stock);
