using AutoMapper;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Domain.Products;

namespace CurlAndMilanesa.Api.Mapping;

/// <summary>Configura el contrato público del catálogo.</summary>
public sealed class ProductProfile : Profile
{
  /// <summary>Define el mapeo explícito de productos.</summary>
  public ProductProfile()
  {
    CreateMap<Product, ProductResponse>().ConstructUsing(product => new ProductResponse(product.Id, product.Name, product.Price,
        ProductCatalogKeys.CategoryKey(product.Category), ProductCatalogKeys.RubroKey(product.Rubro),
        product.Description, string.Empty, product.CaloriasAprox, product.ProteinasGramos,
        product.PorcionOTipo, product.Stock)).ForAllMembers(options => options.Ignore());
  }
}

internal static class ProductInputMapping
{
  internal static CreateProductInput ToInput(this CreateProductRequest p) => new(p.Name, p.Price, ProductCatalogKeys.ParseCategory(p.Category),
    ProductCatalogKeys.ParseRubro(p.Rubro), p.Description, p.Image, p.CaloriasAprox, p.ProteinasGramos, p.PorcionOTipo, p.Stock);

  internal static UpdateProductInput ToInput(this UpdateProductRequest p) => new(p.Name, p.Price,
    ProductCatalogKeys.ParseCategory(p.Category), ProductCatalogKeys.ParseRubro(p.Rubro), p.Description, p.Image, p.CaloriasAprox,
    p.ProteinasGramos, p.PorcionOTipo, p.Stock);
}
