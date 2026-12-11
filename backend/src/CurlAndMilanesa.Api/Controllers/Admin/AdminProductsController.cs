using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Api.Mapping;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Application.Handlers.Catalog.CreateProduct;
using CurlAndMilanesa.Application.Handlers.Catalog.DeleteProduct;
using CurlAndMilanesa.Application.Handlers.Catalog.ListProducts;
using CurlAndMilanesa.Application.Handlers.Catalog.UpdateProduct;
using CurlAndMilanesa.Application.Handlers.Catalog.UploadProductImage;
using CurlAndMilanesa.Application.Services.Catalog;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurlAndMilanesa.Api.Controllers.Admin;

/// <summary>Gestiona el catálogo administrativo.</summary>
[ApiController]
[Route("api/admin/products")]
[Authorize(Policy = "AdminOnly")]
public sealed class AdminProductsController(IMediator mediator, ProductResponseMapper productMapper,
                                            IValidator<CreateProductRequest> createValidator, IValidator<UpdateProductRequest> updateValidator,
                                            IValidator<ProductFilter> filterValidator) : ControllerBase
{
  /// <summary>Lista los productos del backoffice con los mismos filtros del catálogo.</summary>
  /// <param name="rubro">Filtra por rubro.</param>
  /// <param name="categoria">Filtra por categoría.</param>
  /// <param name="minProteina">Proteínas mínimas en gramos.</param>
  /// <param name="maxPrecio">Precio máximo.</param>
  /// <param name="q">Texto a buscar.</param>
  /// <param name="sortBy">Campo de orden.</param>
  /// <param name="sortDirection">Dirección del orden.</param>
  /// <param name="page">Página (desde 1).</param>
  /// <param name="pageSize">Elementos por página.</param>
  /// <param name="ct">Token de cancelación de la solicitud.</param>
  /// <response code="200">Página de productos.</response>
  /// <response code="401">Falta el token o es inválido.</response>
  /// <response code="403">La cuenta no es administradora.</response>
  /// <response code="422">Filtros inválidos (<c>VALIDATION_ERROR</c>).</response>
  [HttpGet]
  [ProducesResponseType(typeof(PagedResponse<ProductResponse>), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
  public async Task<PagedResponse<ProductResponse>> List([FromQuery] string? rubro, [FromQuery] string? categoria, [FromQuery] int? minProteina, [FromQuery] int? maxPrecio, [FromQuery] string? q, [FromQuery] string? sortBy, [FromQuery] string? sortDirection, [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
  {
    var filter = new ProductFilter(rubro, categoria, minProteina, maxPrecio, q, sortBy, sortDirection, page, pageSize);
    await filterValidator.ValidateAndThrowAsync(filter, ct);
    return (await mediator.Send(new ListProductsQuery(filter), ct)).Map(product => productMapper.Map(product));
  }


  /// <summary>Crea un producto.</summary>
  /// <response code="201">Producto creado. El encabezado <c>Location</c> apunta al producto.</response>
  /// <response code="401">Falta el token o es inválido.</response>
  /// <response code="403">La cuenta no es administradora.</response>
  /// <response code="422">Datos inválidos (<c>VALIDATION_ERROR</c>).</response>
  [HttpPost]
  [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
  public async Task<IActionResult> Create(CreateProductRequest request, CancellationToken ct)
  {
    await createValidator.ValidateAndThrowAsync(request, ct);
    var product = await mediator.Send(new CreateProductCommand(request.ToInput()), ct);
    return Created($"/api/products/{product.Id}", productMapper.Map(product));
  }


  /// <summary>Actualiza un producto.</summary>
  /// <param name="id">Identificador del producto.</param>
  /// <param name="request">Datos nuevos del producto.</param>
  /// <param name="ct">Token de cancelación de la solicitud.</param>
  /// <response code="200">Producto actualizado.</response>
  /// <response code="401">Falta el token o es inválido.</response>
  /// <response code="403">La cuenta no es administradora.</response>
  /// <response code="404">No existe el producto (<c>NOT_FOUND</c>).</response>
  /// <response code="422">Datos inválidos (<c>VALIDATION_ERROR</c>).</response>
  [HttpPut("{id:int}")]
  [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
  public async Task<ProductResponse> Update(int id, UpdateProductRequest request, CancellationToken ct)
  {
    await updateValidator.ValidateAndThrowAsync(request, ct);
    return productMapper.Map(await mediator.Send(new UpdateProductCommand(id, request.ToInput()), ct));
  }


  /// <summary>Sube la imagen de un producto y devuelve el producto con su URL pública.</summary>
  /// <remarks>Envío como <c>multipart/form-data</c> con el campo <c>file</c>. Tamaño máximo: <see cref="ProductImageService.MaxBytes"/> bytes.</remarks>
  /// <param name="id">Identificador del producto.</param>
  /// <param name="file">Imagen a subir.</param>
  /// <param name="ct">Token de cancelación de la solicitud.</param>
  /// <response code="200">Imagen guardada. Incluye <c>imageUrl</c>.</response>
  /// <response code="401">Falta el token o es inválido.</response>
  /// <response code="403">La cuenta no es administradora.</response>
  /// <response code="404">No existe el producto (<c>NOT_FOUND</c>).</response>
  /// <response code="413">La solicitud supera el tamaño permitido.</response>
  /// <response code="415">Tipo de contenido no soportado (se espera <c>multipart/form-data</c>).</response>
  /// <response code="422">Tipo de imagen no admitido (<c>IMAGE_TYPE_NOT_SUPPORTED</c>) o archivo demasiado grande (<c>IMAGE_TOO_LARGE</c>).</response>
  [HttpPost("{id:int}/image")]
  [Consumes("multipart/form-data")]
  [RequestSizeLimit(ProductImageService.MaxBytes + 64 * 1024)]
  [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
  [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
  public async Task<ProductResponse> UploadImage(int id, IFormFile file, CancellationToken ct)
  {
    await using var stream = file.OpenReadStream();
    var product = await mediator.Send(new UploadProductImageCommand(id, stream, file.ContentType, file.Length), ct);
    return productMapper.Map(product);
  }


  /// <summary>Elimina un producto.</summary>
  /// <param name="id">Identificador del producto.</param>
  /// <param name="ct">Token de cancelación de la solicitud.</param>
  /// <response code="204">Producto eliminado.</response>
  /// <response code="401">Falta el token o es inválido.</response>
  /// <response code="403">La cuenta no es administradora.</response>
  /// <response code="404">No existe el producto (<c>NOT_FOUND</c>).</response>
  [HttpDelete("{id:int}")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  public async Task<IActionResult> Delete(int id, CancellationToken ct)
  {
    await mediator.Send(new DeleteProductCommand(id), ct);
    return NoContent();
  }
}
