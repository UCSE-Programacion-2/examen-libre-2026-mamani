/**
 * json-store.js — acceso mínimo a localStorage para datos JSON del navegador.
 *
 * Solo guarda lo que es propio del navegador: el carrito y la sesión (tokens y usuario).
 * Los datos del negocio (catálogo, pedidos, cuentas) viven en la API.
 * El tema claro/oscuro sigue usando texto plano en utils/theme.js (ver su comentario).
 */

/** Claves de localStorage. El sufijo indica la versión del formato guardado. */
export const KEYS = {
  CART: 'cm_cart_v2', // líneas del carrito: [{ productId, qty }]
  SESSION: 'cm_session_v3', // { user } (los tokens no se guardan aquí: refresh en cookie HttpOnly, access en memoria)
};

/**
 * Lee una clave y la convierte a objeto. Si no existe o el JSON está dañado, devuelve el valor de respaldo.
 * @param {string} key - Clave de localStorage.
 * @param {*} fallback - Valor a devolver si no hay dato válido.
 * @returns {*} Dato leído o fallback.
 */
export function readJson(key, fallback) {
  const raw = localStorage.getItem(key);
  if (raw === null) return fallback;
  try {
    return JSON.parse(raw);
  } catch {
    return fallback;
  }
}

/**
 * Convierte un valor a JSON y lo guarda bajo una clave.
 * @param {string} key - Clave de localStorage.
 * @param {*} value - Objeto o lista a guardar.
 */
export function writeJson(key, value) {
  localStorage.setItem(key, JSON.stringify(value));
}

/**
 * Borra una clave. Se usa al cerrar sesión y para limpiar datos del formato anterior (cuentas locales).
 * @param {string} key - Clave de localStorage.
 */
export function removeKey(key) {
  localStorage.removeItem(key);
}
