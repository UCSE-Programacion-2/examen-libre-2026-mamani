namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Datos públicos de un producto. ImageUrl es la URL pública de la imagen (vacía si aún no se subió).</summary>
public sealed record ProductResponse(int Id, string Name, int Price, string Category, string Rubro,
                                    string Description, string ImageUrl, int CaloriasAprox, int ProteinasGramos, string PorcionOTipo, int Stock);
