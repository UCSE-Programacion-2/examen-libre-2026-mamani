using CurlAndMilanesa.Application.Common;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Domain.Products;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Catalog.ListProducts;

/// <summary>Representa la solicitud ListProducts.</summary>
public sealed record ListProductsQuery(ProductFilter Filter) : IRequest<PagedResult<Product>>;
