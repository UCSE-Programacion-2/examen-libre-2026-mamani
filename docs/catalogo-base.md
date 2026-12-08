# Catálogo base — Curl & Milanesa

Token de autoría: `LIBRE2026-MAMANI-CM`

Precios, calorías, proteínas y stock son valores ficticios de ejemplo, no datos nutricionales verificados.

## Categoría `minutas-rotiseria` (rubro `rotiseria`)

| Producto | Precio (ARS) | kcal | Proteína (g) | Porción | Duración | Unidad | Stock |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Milanesa Napolitana Proteica | 9800 | 640 | 52 | Individual | — | — | 25 |
| Sándwich de Suprema Post-Entreno | 8500 | 580 | 42 | Individual | — | — | 20 |
| Milanesa a Caballo XL | 14500 | 1100 | 65 | Para compartir | — | — | 15 |
| Papas al Horno Especiadas | 4500 | 320 | 6 | Individual | — | — | 30 |

## Categoría `viandas-fitness` (rubro `rotiseria`)

| Producto | Precio (ARS) | kcal | Proteína (g) | Porción | Duración | Unidad | Stock |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Bowl Pollo + Arroz Integral | 7900 | 520 | 40 | Individual | — | — | 20 |
| Tortilla de Avena y Claras | 5500 | 350 | 28 | Individual | — | — | 18 |
| Pechuga Grillada + Puré de Batata | 8200 | 480 | 45 | Individual | — | — | 20 |
| Ensalada César con Pollo Crispy | 7600 | 450 | 32 | Individual | — | — | 15 |

## Categoría `gimnasio-pases` (rubro `gimnasio`)

| Producto | Precio (ARS) | kcal | Proteína (g) | Porción | Duración | Unidad | Stock |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Pase Mensual Musculación | 25000 | 0 | 0 | — | Mensual | — | 50 |
| Pase Semanal Cross-Training | 10000 | 0 | 0 | — | Semanal | — | 30 |
| Botella Shaker 700ml | 6000 | 0 | 0 | — | — | Unidad | 40 |
| Straps de Levantamiento | 7000 | 0 | 0 | — | — | Unidad | 25 |

## Descripciones para el seed

- **Milanesa Napolitana Proteica:** Pechuga grillada empanada en avena con salsa casera y mozzarella magra.
- **Sándwich de Suprema Post-Entreno:** Suprema grillada en pan integral con vegetales frescos.
- **Milanesa a Caballo XL:** Milanesa grande con dos huevos, ideal para compartir.
- **Papas al Horno Especiadas:** Papas horneadas con especias, sin fritura.
- **Bowl Pollo + Arroz Integral:** Pollo grillado con arroz integral y vegetales.
- **Tortilla de Avena y Claras:** Tortilla de claras de huevo y avena.
- **Pechuga Grillada + Puré de Batata:** Pechuga a la plancha con puré de batata.
- **Ensalada César con Pollo Crispy:** Hojas verdes, pollo crocante, queso y aderezo César.
- **Pase Mensual Musculación:** Acceso a la sala de musculación durante un mes.
- **Pase Semanal Cross-Training:** Acceso a las clases de cross-training durante una semana.
- **Botella Shaker 700ml:** Vaso mezclador de 700 ml para batidos.
- **Straps de Levantamiento:** Correas de agarre para ejercicios de tracción.

## Campos de cada producto

`name`, `price`, `category`, `rubro`, `description`, `image`, `caloriasAprox`, `proteinasGramos`, `porcionOTipo`, `stock`. Mongoose agrega `createdAt` y `updatedAt`. La `image` se completa en el seed.

Las columnas **Porción**, **Duración** y **Unidad** se separan solo para facilitar la lectura. En la base de datos son el campo único `porcionOTipo`, como exige la consigna: se guarda el valor que no sea «—».

## Resumen

| Categoría | Rubro | Productos |
|---|---|---|
| `minutas-rotiseria` | `rotiseria` | 4 |
| `viandas-fitness` | `rotiseria` | 4 |
| `gimnasio-pases` | `gimnasio` | 4 |

## Regla Combo Pump & Mila

Con al menos 1 ítem de `gimnasio` y 1 de `rotiseria` en el carrito se aplica 10 % de descuento.
