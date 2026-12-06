/**
 * products.js — INVENTARIO: lectura y guardado de productos.
 *
 * Responsabilidad única: la lista de productos. No sabe nada de carrito ni de pedidos.
 * Quién lo usa: catalog.js, product.js, admin-inventory.js, cart.js y orders.js.
 */

import { KEYS, readListOrSeed, writeJson } from './json-store.js';
import { INITIAL_PRODUCTS } from './data.js';

/**
 * Devuelve todos los productos. En la primera visita carga INITIAL_PRODUCTS.
 * @returns {Array<Object>} Lista de productos.
 */
export function getProducts() {
  return readListOrSeed(KEYS.PRODUCTS, INITIAL_PRODUCTS);
}

/**
 * Reemplaza la lista completa de productos guardada.
 * @param {Array<Object>} products - Nueva lista.
 */
export function saveProducts(products) {
  writeJson(KEYS.PRODUCTS, products);
}

/**
 * Busca un producto por id.
 * @param {number|string} productId - Id del producto (se convierte a número).
 * @returns {Object|undefined} Producto, o undefined si fue borrado.
 */
export function findProduct(productId) {
  return getProducts().find((p) => p.id === Number(productId));
}
