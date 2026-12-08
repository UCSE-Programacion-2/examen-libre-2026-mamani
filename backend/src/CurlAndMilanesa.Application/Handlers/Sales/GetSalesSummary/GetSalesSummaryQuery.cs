using CurlAndMilanesa.Application.Contracts;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Sales.GetSalesSummary;

/// <summary>Representa la solicitud GetSalesSummary.</summary>
public sealed record GetSalesSummaryQuery(int BestsellersLimit = 4) : IRequest<SalesSummary>;
