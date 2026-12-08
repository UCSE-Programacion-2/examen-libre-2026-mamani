using CurlAndMilanesa.Api.Mapping;
using MediatR;
using CurlAndMilanesa.Application.Handlers.Catalog.ListProducts;
using CurlAndMilanesa.Application.Handlers.Catalog.CreateProduct;
using CurlAndMilanesa.Application.Handlers.Catalog.UpdateProduct;
using CurlAndMilanesa.Application.Handlers.Catalog.DeleteProduct;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Application.Services.Catalog;
using CurlAndMilanesa.Application.Handlers.Catalog.UploadProductImage;
using FluentValidation;
using CurlAndMilanesa.Application.Contracts;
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
  [HttpGet]
  public async Task<PagedResponse<ProductResponse>> List([FromQuery] string? rubro, [FromQuery] string? categoria, [FromQuery] int? minProteina, [FromQuery] int? maxPrecio, [FromQuery] string? q, [FromQuery] string? sortBy, [FromQuery] string? sortDirection, [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
  {
    var filter = new ProductFilter(rubro, categoria, minProteina, maxPrecio, q, sortBy, sortDirection, page, pageSize);
    await filterValidator.ValidateAndThrowAsync(filter, ct);
    return (await mediator.Send(new ListProductsQuery(filter), ct)).Map(p => productMapper.Map(p));
  }


  /// <summary>Crea un producto.</summary>
  [HttpPost]
  public async Task<IActionResult> Create(CreateProductRequest request, CancellationToken ct)
  {
    await createValidator.ValidateAndThrowAsync(request, ct);
    var product = await mediator.Send(new CreateProductCommand(request.ToInput()), ct);
    return Created($"/api/products/{product.Id}", productMapper.Map(product));
  }


  /// <summary>Actualiza un producto.</summary>
  [HttpPut("{id:int}")]
  public async Task<ProductResponse> Update(int id, UpdateProductRequest request, CancellationToken ct)
  {
    await updateValidator.ValidateAndThrowAsync(request, ct);
    return productMapper.Map(await mediator.Send(new UpdateProductCommand(id, request.ToInput()), ct));
  }


  /// <summary>Sube la imagen de un producto y devuelve el producto con su URL pública.</summary>
  [HttpPost("{id:int}/image")]
  [Consumes("multipart/form-data")]
  [RequestSizeLimit(ProductImageService.MaxBytes + 64 * 1024)]
  public async Task<ProductResponse> UploadImage(int id, IFormFile file, CancellationToken ct)
  {
    await using var stream = file.OpenReadStream();
    var product = await mediator.Send(new UploadProductImageCommand(id, stream, file.ContentType, file.Length), ct);
    return productMapper.Map(product);
  }


  /// <summary>Elimina un producto.</summary>
  [HttpDelete("{id:int}")]
  public async Task<IActionResult> Delete(int id, CancellationToken ct)
  {
    await mediator.Send(new DeleteProductCommand(id), ct);
    return NoContent();
  }
}
