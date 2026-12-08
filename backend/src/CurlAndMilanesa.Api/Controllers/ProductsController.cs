using CurlAndMilanesa.Api.Mapping;
using AutoMapper;
using MediatR;
using CurlAndMilanesa.Application.Handlers.Catalog.ListProducts;
using CurlAndMilanesa.Application.Handlers.Catalog.GetProductById;
using CurlAndMilanesa.Api.Contracts;
using FluentValidation;
using CurlAndMilanesa.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace CurlAndMilanesa.Api.Controllers;

/// <summary>Expone consultas del catálogo público.</summary>
[ApiController]
[Route("api/products")]
public sealed class ProductsController(IMediator mediator, ProductResponseMapper productMapper, IValidator<ProductFilter> filterValidator) : ControllerBase
{
    /// <summary>Lista los productos del catálogo público con filtros, orden y paginación.</summary>
    [HttpGet]
    public async Task<PagedResponse<ProductResponse>> List([FromQuery] string? rubro, [FromQuery] string? categoria,
                                                           [FromQuery] int? minProteina, [FromQuery] int? maxPrecio,
                                                           [FromQuery] string? query, [FromQuery] string? sortBy,
                                                           [FromQuery] string? sortDirection, [FromQuery] int page = 1,
                                                           [FromQuery] int pageSize = 50, CancellationToken ct = default)
    {
        var filter = new ProductFilter(rubro, categoria, minProteina, maxPrecio, query, sortBy, sortDirection, page, pageSize);
        await filterValidator.ValidateAndThrowAsync(filter, ct);
        return (await mediator.Send(new ListProductsQuery(filter), ct)).Map(p => productMapper.Map(p));
    }

    /// <summary>Devuelve un producto del catálogo por su identificador.</summary>
    [HttpGet("{id:int}")]
    public async Task<ProductResponse> Get(int id, CancellationToken ct) => productMapper.Map(await mediator.Send(new GetProductByIdQuery(id), ct));
}
