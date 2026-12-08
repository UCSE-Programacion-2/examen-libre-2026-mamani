using CurlAndMilanesa.Domain.Products;

namespace CurlAndMilanesa.Domain.Orders;

/// <summary>Representa una línea de pedido con los datos del producto al comprar.</summary>
public sealed record OrderItem(int ProductId, string Name, int UnitPrice, int Quantity, Rubro Rubro);
