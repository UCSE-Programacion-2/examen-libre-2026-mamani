namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Indicadores y productos más vendidos.</summary>
public sealed record SalesSummaryResponse(long TotalVentas, int CantidadPedidos, int Pendientes,
                                          int ConCombo, decimal TicketPromedio, IReadOnlyList<BestsellerResponse> Bestsellers);
