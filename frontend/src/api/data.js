/**
 * data.js — DATOS INICIALES de la tienda (catálogo, pedidos de ejemplo, etiquetas).
 *
 * Este archivo NO se modifica desde la web. Sirve como "semilla": la primera vez que
 * el navegador abre la tienda, products.js y orders.js copian estos datos a localStorage.
 * Después, los cambios (alta/edición de productos, estados de pedidos) se guardan
 * en localStorage y estos datos quedan solo como punto de partida.
 *
 * Cada producto tiene estos campos:
 *   id              → número único del producto (1, 2, 3...)
 *   name            → nombre visible
 *   price           → precio en pesos argentinos (ARS), número entero
 *   category        → clave de categoría (ver CATEGORY_LABELS)
 *   rubro           → 'rotiseria' o 'gimnasio' (ver RUBRO_LABELS)
 *   description     → texto corto que se muestra en la ficha
 *   image           → ruta relativa a la imagen desde la raíz del sitio
 *   caloriasAprox   → kcal aproximadas (0 si no aplica, ej. pases)
 *   proteinasGramos → gramos de proteína (0 si no aplica)
 *   porcionOTipo    → porción ("Individual") o tipo ("Mensual") del producto
 *   stock           → unidades disponibles para vender
 */

/**
 * Token de autoría del proyecto. Se muestra en el pie de página.
 * Es un dato de identificación del proyecto, no un secreto de seguridad.
 */
export const AUTHOR_TOKEN = 'LIBRE2026-MAMANI-CM';

/**
 * Nombre legible de cada categoría. La clave es el valor guardado en product.category.
 * Ejemplo de uso: CATEGORY_LABELS['viandas-fitness'] → 'Viandas Fitness'.
 */
// Objeto clave → etiqueta: cambiar una clave puede romper la búsqueda por categoría.
export const CATEGORY_LABELS = {
  'minutas-rotiseria': 'Minutas Rotisería',
  'viandas-fitness': 'Viandas Fitness',
  'gimnasio-pases': 'Gimnasio y Pases',
};

/**
 * Nombre legible de cada rubro (área del negocio).
 * 'rotiseria' = comida; 'gimnasio' = pases y accesorios.
 */
export const RUBRO_LABELS = {
  rotiseria: 'Rotisería',
  gimnasio: 'Gimnasio',
};

/**
 * Estados posibles de un pedido. Se usan en el backoffice (select de estado)
 * y en el historial de cuenta. Orden = orden en que aparecen en los selectores.
 */
export const ORDER_STATUS = Object.freeze({
  READY: 'Listo para retirar',
  PREPARING: 'En preparación',
  PICKED_UP: 'Retirado',
  CANCELLED: 'Cancelado',
});

export const ORDER_STATUSES = Object.values(ORDER_STATUS);

/**
 * Catálogo inicial: 12 productos agrupados por categoría.
 * Ver el comentario del archivo para el significado de cada campo.
 */
export const INITIAL_PRODUCTS = [
  {
    id: 1,
    name: 'Milanesa Napolitana Proteica',
    price: 9800,
    category: 'minutas-rotiseria',
    rubro: 'rotiseria',
    description: 'Pechuga grillada empanada en avena con salsa casera y mozzarella magra.',
    image: 'assets/milanesa-napolitana.jpg',
    caloriasAprox: 640,
    proteinasGramos: 52,
    porcionOTipo: 'Individual',
    stock: 25,
  },
  {
    id: 2,
    name: 'Sándwich de Suprema Post-Entreno',
    price: 8500,
    category: 'minutas-rotiseria',
    rubro: 'rotiseria',
    description: 'Suprema grillada en pan integral con vegetales frescos.',
    image: 'assets/sandwich-suprema.jpg',
    caloriasAprox: 580,
    proteinasGramos: 42,
    porcionOTipo: 'Individual',
    stock: 20,
  },
  {
    id: 3,
    name: 'Milanesa a Caballo XL',
    price: 14500,
    category: 'minutas-rotiseria',
    rubro: 'rotiseria',
    description: 'Milanesa grande con dos huevos, ideal para compartir.',
    image: 'assets/milanesa-caballo-xl.jpg',
    caloriasAprox: 1100,
    proteinasGramos: 65,
    porcionOTipo: 'Para compartir',
    stock: 15,
  },
  {
    id: 4,
    name: 'Papas al Horno Especiadas',
    price: 4500,
    category: 'minutas-rotiseria',
    rubro: 'rotiseria',
    description: 'Papas horneadas con especias, sin fritura.',
    image: 'assets/papas-horno.jpg',
    caloriasAprox: 320,
    proteinasGramos: 6,
    porcionOTipo: 'Individual',
    stock: 30,
  },

  {
    id: 5,
    name: 'Bowl Pollo + Arroz Integral',
    price: 7900,
    category: 'viandas-fitness',
    rubro: 'rotiseria',
    description: 'Pollo grillado con arroz integral y vegetales.',
    image: 'assets/bowl-pollo-arroz.jpg',
    caloriasAprox: 520,
    proteinasGramos: 40,
    porcionOTipo: 'Individual',
    stock: 20,
  },
  {
    id: 6,
    name: 'Tortilla de Avena y Claras',
    price: 5500,
    category: 'viandas-fitness',
    rubro: 'rotiseria',
    description: 'Tortilla de claras de huevo y avena.',
    image: 'assets/tortilla-avena.jpg',
    caloriasAprox: 350,
    proteinasGramos: 28,
    porcionOTipo: 'Individual',
    stock: 18,
  },
  {
    id: 7,
    name: 'Pechuga Grillada + Puré de Batata',
    price: 8200,
    category: 'viandas-fitness',
    rubro: 'rotiseria',
    description: 'Pechuga a la plancha con puré de batata.',
    image: 'assets/pechuga-pure-batata.jpg',
    caloriasAprox: 480,
    proteinasGramos: 45,
    porcionOTipo: 'Individual',
    stock: 20,
  },
  {
    id: 8,
    name: 'Ensalada César con Pollo Crispy',
    price: 7600,
    category: 'viandas-fitness',
    rubro: 'rotiseria',
    description: 'Hojas verdes, pollo crocante, queso y aderezo César.',
    image: 'assets/ensalada-cesar.jpg',
    caloriasAprox: 450,
    proteinasGramos: 32,
    porcionOTipo: 'Individual',
    stock: 15,
  },

  {
    id: 9,
    name: 'Pase Mensual Musculación',
    price: 25000,
    category: 'gimnasio-pases',
    rubro: 'gimnasio',
    description: 'Acceso a la sala de musculación durante un mes.',
    image: 'assets/pase-mensual.jpg',
    caloriasAprox: 0,
    proteinasGramos: 0,
    porcionOTipo: 'Mensual',
    stock: 50,
  },
  {
    id: 10,
    name: 'Pase Semanal Cross-Training',
    price: 10000,
    category: 'gimnasio-pases',
    rubro: 'gimnasio',
    description: 'Acceso a las clases de cross-training durante una semana.',
    image: 'assets/pase-semanal.jpg',
    caloriasAprox: 0,
    proteinasGramos: 0,
    porcionOTipo: 'Semanal',
    stock: 30,
  },
  {
    id: 11,
    name: 'Botella Shaker 700ml',
    price: 6000,
    category: 'gimnasio-pases',
    rubro: 'gimnasio',
    description: 'Vaso mezclador de 700 ml para batidos.',
    image: 'assets/botella-shaker.jpg',
    caloriasAprox: 0,
    proteinasGramos: 0,
    porcionOTipo: 'Unidad',
    stock: 40,
  },
  {
    id: 12,
    name: 'Straps de Levantamiento',
    price: 7000,
    category: 'gimnasio-pases',
    rubro: 'gimnasio',
    description: 'Correas de agarre para ejercicios de tracción.',
    image: 'assets/straps-levantamiento.jpg',
    caloriasAprox: 0,
    proteinasGramos: 0,
    porcionOTipo: 'Unidad',
    stock: 25,
  },
];

/**
 * Pedidos de ejemplo que aparecen en el historial y en el backoffice la primera vez.
 * Campos principales:
 *   id         → código del pedido ("CM-2048")
 *   items      → líneas del pedido: { productId, name, qty, price } (price = precio unitario)
 *   hasCombo   → true si el pedido activó el 10% OFF del Combo Pump & Mila
 *   savings    → cuánto se descontó por el combo (en ARS)
 *   total      → total final pagado (ya con el descuento)
 *   status     → uno de ORDER_STATUSES
 */
export const INITIAL_ORDERS = [
  {
    id: 'CM-2048',
    date: 'Hoy · 12:40 hs · Retiro en local',
    shortDate: 'Hoy 12:40',
    customer: 'Mateo Quispe',
    email: 'mateo.quispe@jujuy.com',
    items: [
      { productId: 1, name: 'Milanesa Napolitana Proteica', qty: 1, price: 9800 },
      { productId: 10, name: 'Pase Semanal Cross-Training', qty: 1, price: 10000 },
    ],
    hasCombo: true,
    savings: 1980,
    total: 17820,
    status: ORDER_STATUS.READY,
  },
  {
    id: 'CM-2047',
    date: 'Hoy · 12:15 hs · Retiro en local',
    shortDate: 'Hoy 12:15',
    customer: 'Lucía Aramayo',
    email: 'lucia.aramayo@jujuy.com',
    items: [
      { productId: 9, name: 'Pase Mensual Musculación', qty: 1, price: 25000 },
      { productId: 5, name: 'Bowl Pollo + Arroz Integral', qty: 1, price: 7900 },
    ],
    hasCombo: true,
    savings: 3290,
    total: 29610,
    status: ORDER_STATUS.PREPARING,
  },
  {
    id: 'CM-2046',
    date: 'Hoy · 11:50 hs · Retiro en local',
    shortDate: 'Hoy 11:50',
    customer: 'Facundo Vilte',
    email: 'facu.vilte@jujuy.com',
    items: [{ productId: 7, name: 'Pechuga Grillada + Puré de Batata', qty: 2, price: 8200 }],
    hasCombo: false,
    savings: 0,
    total: 16400,
    status: ORDER_STATUS.PICKED_UP,
  },
];
