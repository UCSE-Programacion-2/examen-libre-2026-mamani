using CurlAndMilanesa.Api.Validation;
using Xunit;

namespace CurlAndMilanesa.UnitTests;

public sealed class PageQueryValidatorTests
{
  private readonly PageQueryValidator validator = new();

  [Theory]
  [InlineData(1, 1)]
  [InlineData(2, 50)]
  [InlineData(1, 100)]
  public void Accepts_page_and_page_size_inside_range(int page, int pageSize)
  {
    Assert.True(validator.Validate(new PageQuery(page, pageSize)).IsValid);
  }

  [Theory]
  [InlineData(0, 50)]
  [InlineData(-3, 50)]
  public void Rejects_page_below_one(int page, int pageSize)
  {
    var result = validator.Validate(new PageQuery(page, pageSize));

    Assert.Contains(result.Errors, error => error.PropertyName == nameof(PageQuery.Page));
  }

  [Theory]
  [InlineData(0)]
  [InlineData(-1)]
  [InlineData(101)]
  public void Rejects_page_size_outside_one_to_one_hundred(int pageSize)
  {
    var result = validator.Validate(new PageQuery(1, pageSize));

    Assert.Contains(result.Errors, error => error.PropertyName == nameof(PageQuery.PageSize));
  }
}
