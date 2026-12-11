namespace CurlAndMilanesa.Api.Extensions;

/// <summary>Configura los orígenes autorizados para la API.</summary>
public static class ApiCorsExtensions
{ /// <summary>Agrega la política CORS basada en configuración.</summary>
  public static IServiceCollection AddApiCors(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddCors(options => options.AddPolicy("configured", policy =>
        policy.WithOrigins(configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
            .AllowAnyHeader().AllowAnyMethod()
            // Necesario para que el navegador envíe la cookie del refresh token (orígenes explícitos, nunca comodín).
            .AllowCredentials()));
    return services;
  }
}
