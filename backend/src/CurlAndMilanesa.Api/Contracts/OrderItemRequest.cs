namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Producto y cantidad solicitados.</summary>
public sealed record OrderItemRequest(int ProductId, int Quantity);
