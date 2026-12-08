using CurlAndMilanesa.Domain.Products;
namespace CurlAndMilanesa.Infrastructure.Persistence.MongoDB.Seeding;

/// <summary>Proporciona los productos del catálogo inicial opcional.</summary>
internal static class CatalogSeedData
{
  /// <summary>Construye el catálogo inicial opcional.</summary>
  public static IReadOnlyList<Product> Create() =>
  [
      Product.Create(1, "Milanesa Napolitana Proteica", 9800, ProductCategory.MinutasRotiseria, Rubro.Rotiseria, "Pechuga grillada empanada en avena con salsa casera y mozzarella magra.", "", 640, 52, "Individual", 25),
      Product.Create(2, "Sándwich de Suprema Post-Entreno", 8500, ProductCategory.MinutasRotiseria, Rubro.Rotiseria, "Suprema grillada en pan integral con vegetales frescos.", "", 580, 42, "Individual", 20),
      Product.Create(3, "Milanesa a Caballo XL", 14500, ProductCategory.MinutasRotiseria, Rubro.Rotiseria, "Milanesa grande con dos huevos, ideal para compartir.", "", 1100, 65, "Para compartir", 15),
      Product.Create(4, "Papas al Horno Especiadas", 4500, ProductCategory.MinutasRotiseria, Rubro.Rotiseria, "Papas horneadas con especias, sin fritura.", "", 320, 6, "Individual", 30),
      Product.Create(5, "Bowl Pollo + Arroz Integral", 7900, ProductCategory.ViandasFitness, Rubro.Rotiseria, "Pollo grillado con arroz integral y vegetales.", "", 520, 40, "Individual", 20),
      Product.Create(6, "Tortilla de Avena y Claras", 5500, ProductCategory.ViandasFitness, Rubro.Rotiseria, "Tortilla de claras de huevo y avena.", "", 350, 28, "Individual", 18),
      Product.Create(7, "Pechuga Grillada + Puré de Batata", 8200, ProductCategory.ViandasFitness, Rubro.Rotiseria, "Pechuga a la plancha con puré de batata.", "", 480, 45, "Individual", 20),
      Product.Create(8, "Ensalada César con Pollo Crispy", 7600, ProductCategory.ViandasFitness, Rubro.Rotiseria, "Hojas verdes, pollo crocante, queso y aderezo César.", "", 450, 32, "Individual", 15),
      Product.Create(9, "Pase Mensual Musculación", 25000, ProductCategory.GimnasioPases, Rubro.Gimnasio, "Acceso a la sala de musculación durante un mes.", "", 0, 0, "Mensual", 50),
      Product.Create(10, "Pase Semanal Cross-Training", 10000, ProductCategory.GimnasioPases, Rubro.Gimnasio, "Acceso a las clases de cross-training durante una semana.", "", 0, 0, "Semanal", 30),
      Product.Create(11, "Botella Shaker 700ml", 6000, ProductCategory.GimnasioPases, Rubro.Gimnasio, "Vaso mezclador de 700 ml para batidos.", "", 0, 0, "Unidad", 40),
      Product.Create(12, "Straps de Levantamiento", 7000, ProductCategory.GimnasioPases, Rubro.Gimnasio, "Correas de agarre para ejercicios de tracción.", "", 0, 0, "Unidad", 25),
   ];
}
