
using Microsoft.OpenApi;
using System.Reflection;

namespace CurlAndMilanesa.Api.Extensions
{
  public static class ApiOpenApiExtensions
  {
    /// <summary>Registra el generador de OpenAPI con títulos, comentarios XML y el esquema de seguridad Bearer.</summary>
    public static IServiceCollection AddApiOpenApi(this IServiceCollection services)
    {
      services.AddEndpointsApiExplorer();
      services.AddSwaggerGen(options =>
      {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
          Title = "Curl & Milanesa API",
          Version = "v1",
          Description = "API del backend de Curl & Milanesa: catálogo, pedidos, autenticación y administración.",
        });
        // Los comentarios XML de controladores y contratos pasan a ser descripciones de la documentación.
        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile), includeControllerXmlComments: true);
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
          Name = "Authorization",
          Description = "Token de acceso: escribir 'Bearer' seguido del access token.",
          In = ParameterLocation.Header,
          Type = SecuritySchemeType.Http,
          Scheme = "bearer",
          BearerFormat = "JWT",
        });
        options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
          [new OpenApiSecuritySchemeReference("Bearer", document)] = [],
        });
      });
      return services;
    }

    /// <summary>Expone el JSON de OpenAPI y Swagger UI según el entorno o la configuración <c>Swagger:Enabled</c>.</summary>
    public static WebApplication MapApiOpenApi(this WebApplication app)
    {
      var enabled = app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Swagger:Enabled");
      if (!enabled)
      {
        return app;
      }
      app.UseSwagger();
      app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "Curl & Milanesa v1"));
      return app;
    }
  }
}
