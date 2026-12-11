using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using CurlAndMilanesa.Api.Mapping;
using CurlAndMilanesa.Api.Seeding;
using CurlAndMilanesa.Api.Validation;
using CurlAndMilanesa.Application.Handlers.Catalog.ListProducts;
using CurlAndMilanesa.Application.Services.Auth;
using CurlAndMilanesa.Application.Services.Catalog;
using CurlAndMilanesa.Application.Services.Memberships;
using CurlAndMilanesa.Application.Services.Orders;
using CurlAndMilanesa.Application.Services.Sales;
using FluentValidation;

namespace CurlAndMilanesa.Api.Extensions;
/// <summary>Registra los casos de uso y validadores de la API.</summary>
public static class ApiApplicationExtensions
{
  /// <summary>Agrega servicios de aplicación y validación de solicitudes.</summary>
  public static IServiceCollection AddApiApplication(this IServiceCollection services)
  {
    services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(ListProductsQuery).Assembly));
    services.AddSingleton<IMapper>(new MapperConfiguration(cfg => cfg.AddMaps(typeof(ProductProfile).Assembly), NullLoggerFactory.Instance).CreateMapper());
    services.AddSingleton<ProductResponseMapper>();
    services.AddHostedService<CatalogImageSeeder>();
    services.AddScoped<AuthService>();
    services.AddScoped<ProductCatalogService>();
    services.AddScoped<ProductAdminService>();
    services.AddScoped<ProductImageService>();
    services.AddScoped<OrderPlacementService>();
    services.AddScoped<OrderQueryService>();
    services.AddScoped<MembershipBackfillService>();
    services.AddScoped<OrderStatusService>();
    services.AddScoped<MembershipService>();
    services.AddScoped<SalesService>();
    services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>(filter: filter => filter.ValidatorType != typeof(GuestCheckoutValidator));
    services.AddScoped<GuestCheckoutValidator>();
    return services;
  }
}
