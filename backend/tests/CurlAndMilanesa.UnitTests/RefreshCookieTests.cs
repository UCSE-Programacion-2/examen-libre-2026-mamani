using CurlAndMilanesa.Api.Auth;
using Xunit;

namespace CurlAndMilanesa.UnitTests;

public sealed class RefreshCookieTests
{
  private static readonly DateTimeOffset Expires = new(2027, 1, 9, 12, 0, 0, TimeSpan.Zero);

  [Fact]
  public void Cookie_is_http_only_scoped_to_auth_routes_and_lax_same_site()
  {
    var options = RefreshCookie.Options(Expires, secure: true);

    Assert.True(options.HttpOnly);
    Assert.Equal("/api/auth", options.Path);
    Assert.Equal(Microsoft.AspNetCore.Http.SameSiteMode.Lax, options.SameSite);
    Assert.Equal(Expires, options.Expires);
  }

  [Fact]
  public void Secure_flag_follows_environment_so_development_over_http_still_works()
  {
    Assert.True(RefreshCookie.Options(Expires, secure: true).Secure);
    Assert.False(RefreshCookie.Options(Expires, secure: false).Secure);
  }

  [Fact]
  public void Cookie_name_is_stable()
  {
    Assert.Equal("cm_refresh", RefreshCookie.Name);
  }

  [Fact]
  public void SameSite_none_always_requires_secure()
  {
    var options = RefreshCookie.Options(Expires, secure: false, sameSite: Microsoft.AspNetCore.Http.SameSiteMode.None);

    Assert.True(options.Secure);
    Assert.Equal(Microsoft.AspNetCore.Http.SameSiteMode.None, options.SameSite);
  }

  [Theory]
  [InlineData(null, Microsoft.AspNetCore.Http.SameSiteMode.Lax)]
  [InlineData("", Microsoft.AspNetCore.Http.SameSiteMode.Lax)]
  [InlineData("Lax", Microsoft.AspNetCore.Http.SameSiteMode.Lax)]
  [InlineData("Strict", Microsoft.AspNetCore.Http.SameSiteMode.Strict)]
  [InlineData("None", Microsoft.AspNetCore.Http.SameSiteMode.None)]
  public void Parses_configured_same_site(string? configured, Microsoft.AspNetCore.Http.SameSiteMode expected)
  {
    Assert.Equal(expected, RefreshCookie.ParseSameSite(configured));
  }

  [Fact]
  public void Rejects_unknown_same_site_value_at_startup()
  {
    Assert.Throws<InvalidOperationException>(() => RefreshCookie.ParseSameSite("Sometimes"));
  }
}
