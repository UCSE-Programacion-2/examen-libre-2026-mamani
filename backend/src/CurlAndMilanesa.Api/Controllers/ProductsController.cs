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
    /// <param name="rubro">Filtra por rubro.</param>
    /// <param name="categoria">Filtra por categoría.</param>
    /// <param name="minProteina">Proteínas mínimas en gramos.</param>
    /// <param name="maxPrecio">Precio máximo.</param>
    /// <param name="query">Texto a buscar en el nombre o la descripción.</param>
    /// <param name="sortBy">Campo de orden.</param>
    /// <param name="sortDirection">Dirección del orden.</param>
    /// <param name="page">Página (desde 1).</param>
    /// <param name="pageSize">Elementos por página.</param>
    /// <param name="ct">Token de cancelación de la solicitud.</param>
    /// <response code="200">Página de productos.</response>
    /// <response code="422">Filtros inválidos (<c>VALIDATION_ERROR</c>).</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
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
    /// <param name="id">Identificador del producto.</param>
    /// <param name="ct">Token de cancelación de la solicitud.</param>
    /// <response code="200">Producto encontrado.</response>
    /// <response code="404">No existe el producto (<c>NOT_FOUND</c>).</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ProductResponse> Get(int id, CancellationToken ct) => productMapper.Map(await mediator.Send(new GetProductByIdQuery(id), ct));
}
