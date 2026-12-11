using CurlAndMilanesa.Application.Services.Memberships;
using CurlAndMilanesa.Domain.Products;
using Xunit;

namespace CurlAndMilanesa.UnitTests;

public sealed class MembershipRulesTests
{
  [Fact]
  public void Monthly_gym_pass_ends_one_month_after_start()
  {
    var start = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.Zero);

    Assert.Equal(new DateTimeOffset(2027, 1, 10, 9, 0, 0, TimeSpan.Zero), MembershipRules.EndsAtUtc("Mensual", start));
  }

  [Fact]
  public void Weekly_gym_pass_ends_seven_days_after_start()
  {
    var start = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.Zero);

    Assert.Equal(new DateTimeOffset(2026, 12, 17, 9, 0, 0, TimeSpan.Zero), MembershipRules.EndsAtUtc("Semanal", start));
  }

  [Fact]
  public void Monthly_pass_clamps_to_last_day_of_shorter_month()
  {
    var start = new DateTimeOffset(2027, 1, 31, 0, 0, 0, TimeSpan.Zero);

    Assert.Equal(new DateTimeOffset(2027, 2, 28, 0, 0, 0, TimeSpan.Zero), MembershipRules.EndsAtUtc("Mensual", start));
  }

  [Theory]
  [InlineData("Unidad")]
  [InlineData("")]
  [InlineData("Diaria")]
  public void Other_units_have_no_membership(string porcionOTipo)
  {
    Assert.Null(MembershipRules.EndsAtUtc(porcionOTipo, DateTimeOffset.UtcNow));
  }

  [Fact]
  public void Only_gym_category_with_gym_rubro_and_membership_unit_creates_membership()
  {
    Assert.True(MembershipRules.IsMembershipPass(ProductCategory.GimnasioPases, Rubro.Gimnasio, "Mensual"));
    Assert.True(MembershipRules.IsMembershipPass(ProductCategory.GimnasioPases, Rubro.Gimnasio, "Semanal"));
    Assert.False(MembershipRules.IsMembershipPass(ProductCategory.GimnasioPases, Rubro.Gimnasio, "Unidad"));
    Assert.False(MembershipRules.IsMembershipPass(ProductCategory.MinutasRotiseria, Rubro.Rotiseria, "Mensual"));
  }
}
