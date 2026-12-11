using CurlAndMilanesa.Api.Validation;
using CurlAndMilanesa.Application.Contracts;
using Xunit;

namespace CurlAndMilanesa.UnitTests;

public sealed class ProductFilterValidatorTests
{
  private readonly ProductFilterValidator validator = new();

  [Theory]
  [InlineData(1, 1)]
  [InlineData(3, 50)]
  [InlineData(1, 100)]
  public void Accepts_page_and_page_size_inside_range(int page, int pageSize)
  {
    var result = validator.Validate(new ProductFilter(Page: page, PageSize: pageSize));

    Assert.True(result.IsValid);
  }

  [Theory]
  [InlineData(0, 50)]
  [InlineData(-1, 50)]
  public void Rejects_page_below_one(int page, int pageSize)
  {
    var result = validator.Validate(new ProductFilter(Page: page, PageSize: pageSize));

    Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProductFilter.Page));
  }

  [Theory]
  [InlineData(0)]
  [InlineData(-5)]
  [InlineData(101)]
  public void Rejects_page_size_outside_one_to_one_hundred(int pageSize)
  {
    var result = validator.Validate(new ProductFilter(Page: 1, PageSize: pageSize));

    Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProductFilter.PageSize));
  }
}
