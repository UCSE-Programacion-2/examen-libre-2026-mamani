using CurlAndMilanesa.Domain.Products;

namespace CurlAndMilanesa.Application.Contracts;

/// <summary>Reúne los datos para actualizar un producto.</summary>
public sealed record UpdateProductInput(string Name, int Price, ProductCategory Category, Rubro Rubro,
                                        string Description, string? Image, int CaloriasAprox, int ProteinasGramos,
                                        string PorcionOTipo, int Stock);
