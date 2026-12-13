using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Api.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Xunit;

namespace CurlAndMilanesa.UnitTests;

public sealed class OrdersControllerAuthTests
{
  [Fact]
  public async Task Place_with_invalid_bearer_token_returns_401_instead_of_guest_validation()
  {
    // El token vencido o inválido no debe degradar el pedido a invitado: la API responde 401 para que el cliente renueve la sesión.
    var http = new DefaultHttpContext();
    http.Request.Headers.Authorization = "Bearer token-vencido";
    var controller = new OrdersController(null!, null!, null!, null!, null!)
    {
      ControllerContext = new ControllerContext { HttpContext = http },
    };

    var result = await controller.Place(new PlaceOrderRequest([], null, null), CancellationToken.None);

    Assert.IsType<UnauthorizedResult>(result);
  }
}
