using System.Reflection.Metadata.Ecma335;

namespace CurlAndMilanesa.Api.Extensions
{
  public static class ApiAuthenticationExtensions
  {
    public static IServiceCollection AddApiAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
      return services;
    }
  }
}
