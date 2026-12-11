using System.Text.Json;
using System.Text.Json.Serialization;
using CurlAndMilanesa.Api.Errors;
using CurlAndMilanesa.Api.Extensions;
using CurlAndMilanesa.Infrastructure.Extensions;
using CurlAndMilanesa.Infrastructure.Persistence.MongoDB;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSecurityInfrastructure(builder.Configuration);
builder.Services.AddMongoPersistence(builder.Configuration);
builder.Services.AddBlobImageStorage(builder.Configuration);
builder.Services.AddApiApplication();
builder.Services.AddApiAuthentication(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddApiCors(builder.Configuration);
builder.Services.AddApiRateLimiting(builder.Configuration);
builder.Services.AddControllers(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true).AddJsonOptions(options =>
{
  options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
  options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddApiOpenApi();
var app = builder.Build();
app.UseExceptionHandler();
app.UseCors("configured");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapApiOpenApi();
app.MapControllers();
app.MapHealthChecks("/health");
app.Run();
