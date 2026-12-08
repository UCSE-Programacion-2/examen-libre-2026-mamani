using CurlAndMilanesa.Domain.Products;
using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Catalog.GetProductById;

/// <summary>Representa la solicitud GetProductById.</summary>
public sealed record GetProductByIdQuery(int Id) : IRequest<Product>;
