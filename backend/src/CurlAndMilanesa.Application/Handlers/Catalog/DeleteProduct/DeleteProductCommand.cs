using MediatR;

namespace CurlAndMilanesa.Application.Handlers.Catalog.DeleteProduct;

/// <summary>Representa la solicitud DeleteProduct.</summary>
public sealed record DeleteProductCommand(int Id) : IRequest<Unit>;
