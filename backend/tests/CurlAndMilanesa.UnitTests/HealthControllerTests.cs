using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Api.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace CurlAndMilanesa.UnitTests;

public sealed class HealthControllerTests
{
  [Fact]
  public void Get_returns_ok_status_service_and_configured_token()
  {
    var configuration = new ConfigurationBuilder()
      .AddInMemoryCollection(new Dictionary<string, string?> { ["Health:Token"] = "LIBRE2026-MAMANI-CM" })
      .Build();
    var controller = new HealthController(configuration);

    var result = Assert.IsType<OkObjectResult>(controller.Get());

    var body = Assert.IsType<HealthResponse>(result.Value);
    Assert.Equal("ok", body.Status);
    Assert.Equal("curl_y_milanesa", body.Service);
    Assert.Equal("LIBRE2026-MAMANI-CM", body.Token);
  }
}
