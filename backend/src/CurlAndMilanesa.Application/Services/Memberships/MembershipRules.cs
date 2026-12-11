using CurlAndMilanesa.Domain.Products;

namespace CurlAndMilanesa.Application.Services.Memberships;

/// <summary>Reglas que convierten un pase de gimnasio comprado en una membresía con vencimiento.</summary>
public static class MembershipRules
{
  /// <summary>Indica si una línea de pedido genera membresía: pase de gimnasio con tipo Mensual o Semanal.</summary>
  public static bool IsMembershipPass(ProductCategory category, Rubro rubro, string porcionOTipo) =>
    category == ProductCategory.GimnasioPases && rubro == Rubro.Gimnasio && porcionOTipo is "Mensual" or "Semanal";

  /// <summary>Calcula el vencimiento desde el inicio: Mensual suma un mes calendario y Semanal, siete días. Devuelve null si el tipo no genera membresía.</summary>
  public static DateTimeOffset? EndsAtUtc(string porcionOTipo, DateTimeOffset startedAtUtc) => porcionOTipo switch
  {
    "Mensual" => startedAtUtc.AddMonths(1),
    "Semanal" => startedAtUtc.AddDays(7),
    _ => null,
  };
}
