namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Producto incluido en un pedido.</summary>
public sealed record OrderItemResponse(int ProductId, string Name, int Qty, int Price);
