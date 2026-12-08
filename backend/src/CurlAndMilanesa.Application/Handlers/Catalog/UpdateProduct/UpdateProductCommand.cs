using CurlAndMilanesa.Application.Contracts;
using CurlAndMilanesa.Domain.Products;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Catalog.UpdateProduct;

/// <summary>Representa la solicitud UpdateProduct.</summary>
public sealed record UpdateProductCommand(int Id, UpdateProductInput Input) : IRequest<Product>;
