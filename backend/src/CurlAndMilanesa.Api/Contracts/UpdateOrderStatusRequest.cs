namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Nuevo estado solicitado para un pedido.</summary>
public sealed record UpdateOrderStatusRequest(string Status);
