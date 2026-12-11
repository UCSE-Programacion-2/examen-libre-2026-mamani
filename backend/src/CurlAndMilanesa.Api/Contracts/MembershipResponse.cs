using CurlAndMilanesa.Domain.Memberships;

namespace CurlAndMilanesa.Api.Contracts;

/// <summary>Membresía activa que se muestra al cliente. Omite userId y orderId para no exponer identificadores internos.</summary>
public sealed record MembershipResponse(string Id, string ProductName, DateTimeOffset StartsAtUtc, DateTimeOffset EndsAtUtc)
{
  /// <summary>Proyecta una membresía de dominio al contrato público.</summary>
  public static MembershipResponse From(Membership membership) =>
    new(membership.Id, membership.ProductName, membership.StartsAtUtc, membership.EndsAtUtc);
}
