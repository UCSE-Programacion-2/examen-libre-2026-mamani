/**
 * json-store.js — ACCESO BAJO NIVEL A localStorage.
 *
 * Único lugar que llama a localStorage.getItem / setItem para DATOS (objetos JSON).
 * Los demás módulos de datos (products, cart, orders, session, accounts) lo usan
 * para leer y guardar sin repetir el try/catch.
 *
 * Excepción documentada: el tema claro/oscuro se guarda como TEXTO PLANO
 * ('light' | 'dark') con localStorage directo en utils/theme.js y utils/theme-boot.js.
 * No pasa por aquí porque theme-boot.js es un script clásico (sin import) que debe
 * correr antes de pintar, y el valor no es JSON. Ambos usan la misma clave; la
 * prueba scripts/tests/theme-key.test.mjs impide que se separen.
 *
 * Qué exporta:
 *   KEYS              → nombres de las claves guardadas (con sufijo de versión).
 *   readJson()        → lee una clave y la convierte a objeto de forma segura.
 *   writeJson()       → convierte un objeto a JSON y lo guarda.
 *   readListOrSeed()  → lee una lista; si no existe, la crea desde datos iniciales.
 */

/**
 * Claves de localStorage. El sufijo "_v2" o "_v1" es la versión del formato:
 * si cambia la forma de los datos, se sube la versión para no leer datos viejos.
 */
export const KEYS = {
  PRODUCTS: 'cm_products_v2', // lista de productos (inventario)
  CART: 'cm_cart_v2', // líneas del carrito: [{ productId, qty }]
  ORDERS: 'cm_orders_v2', // historial de pedidos
  USER: 'cm_user_v2', // sesión actual (sin contraseña)
  USERS: 'cm_users_v1', // cuentas con sal y hash, nunca contraseñas
  LOGIN_LOCK: 'cm_login_lock_v1', // intentos fallidos y vencimiento del bloqueo
};

/**
 * Lee una clave y la convierte a objeto. Si no existe o el JSON está dañado,
 * devuelve el valor de respaldo en vez de romper la página.
 *
 * @param {string} key - Clave de localStorage.
 * @param {*} fallback - Valor a devolver si no hay dato válido.
 * @returns {*} Dato leído o fallback.
 */
export function readJson(key, fallback) {
  const raw = localStorage.getItem(key); // texto guardado, o null si no hay nada
  if (raw === null) return fallback;
  try {
    return JSON.parse(raw);
  } catch {
    return fallback;
  }
}

/**
 * Convierte un valor a JSON y lo guarda bajo una clave.
 * Si se cambia el nombre de la clave, los datos anteriores quedan huérfanos.
 *
 * @param {string} key - Clave de localStorage.
 * @param {*} value - Objeto o lista a guardar.
 */
export function writeJson(key, value) {
  localStorage.setItem(key, JSON.stringify(value));
}

/**
 * Lee una lista. Si la clave no existe (primera visita) guarda una copia de la
 * semilla y la devuelve. Si lo guardado no es una lista, también usa la semilla.
 *
 * @param {string} key - Clave de localStorage.
 * @param {Array} seed - Datos iniciales.
 * @returns {Array} Lista lista para usar.
 */
export function readListOrSeed(key, seed) {
  const stored = readJson(key, null);
  if (Array.isArray(stored)) return stored;
  const copy = structuredClone(seed);
  writeJson(key, copy);
  return copy;
}
