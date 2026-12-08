namespace CurlAndMilanesa.Application.Contracts;

/// <summary>Resume las unidades vendidas de un producto.</summary>
public sealed record Bestseller(int ProductId, string Name, int Quantity);
