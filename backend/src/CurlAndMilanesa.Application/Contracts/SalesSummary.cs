namespace CurlAndMilanesa.Application.Contracts;

/// <summary>Reúne indicadores de ventas y productos más vendidos.</summary>
public sealed record SalesSummary(long TotalSales, int OrderCount, int PendingCount, int ComboCount,
                                 decimal AverageTicket, IReadOnlyList<Bestseller> Bestsellers);
