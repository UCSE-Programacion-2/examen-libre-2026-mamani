namespace CurlAndMilanesa.Application.Contracts;

/// <summary>Asocia un producto con la cantidad solicitada.</summary>
public sealed record ProductQuantity(int ProductId, int Quantity);
