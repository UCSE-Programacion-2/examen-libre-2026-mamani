using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Domain.Products;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Catalog.CreateProduct;

/// <summary>Representa la solicitud CreateProduct.</summary>
public sealed record CreateProductCommand(CreateProductInput Input) : IRequest<Product>;
