/**
 * cart.js — CARRITO: agregar, cambiar cantidades y calcular totales.
 *
 * Cada línea guarda sólo { productId, qty }. Precio y nombre se leen siempre del
 * producto actual: un cambio de precio en el inventario se refleja en el carrito.
 *
 * Usa products.js para validar stock. No escribe pedidos (eso es orders.js).
 */

import { KEYS, readListOrSeed, writeJson } from './json-store.js';
import { findProduct } from './products.js';

/** Carrito de visitante la primera vez (un pase y un plato, para activar el combo). */
const DEFAULT_CART = [
  // Cada entrada indica el identificador y la cantidad inicial del producto.
  { productId: 1, qty: 1 },
  { productId: 10, qty: 1 },
];

/**
 * Descuento del "Combo Pump & Mila": 10 % si hay al menos un producto de gimnasio
 * y uno de rotisería. 0.1 = 10 %. Si cambia, cambiar también los textos de la web.
 */
export const COMBO_DISCOUNT_RATE = 0.1;

/**
 * Devuelve las líneas crudas del carrito: [{ productId, qty }].
 * @returns {Array<{productId:number, qty:number}>}
 */
export function getCart() {
  return readListOrSeed(KEYS.CART, DEFAULT_CART);
}

/**
 * Reemplaza el carrito completo.
 * @param {Array<{productId:number, qty:number}>} cart - Nuevas líneas.
 */
export function saveCart(cart) {
  writeJson(KEYS.CART, cart);
}

/**
 * Suma unidades de un producto sin pasar el stock.
 * @param {number|string} productId - Id del producto.
 * @param {number} [qty=1] - Unidades a sumar.
 * @returns {boolean} true si la cantidad realmente subió; false si no hay stock o no existe.
 */
export function addToCart(productId, qty = 1) {
  const id = Number(productId);
  const product = findProduct(id);
  if (!product || product.stock <= 0) return false;

  const cart = getCart();
  const line = cart.find((item) => item.productId === id);
  const before = line ? line.qty : 0;

  if (line) {
    line.qty = Math.min(line.qty + qty, product.stock);
  } else {
    cart.push({ productId: id, qty: Math.min(qty, product.stock) });
  }
  saveCart(cart);

  const after = line ? line.qty : cart[cart.length - 1].qty;
  return after > before;
}

/**
 * Fija la cantidad exacta de una línea. 0 o menos la elimina; no supera el stock.
 * @param {number} productId - Id del producto.
 * @param {number} qty - Cantidad deseada.
 */
export function setCartQty(productId, qty) {
  const id = Number(productId);
  const product = findProduct(id);
  let cart = getCart();

  if (qty <= 0 || !product) {
    cart = cart.filter((item) => item.productId !== id);
  } else {
    const line = cart.find((item) => item.productId === id);
    if (line) line.qty = Math.min(qty, product.stock);
  }
  saveCart(cart);
}

/**
 * Quita un producto del carrito por completo.
 * @param {number} productId - Id del producto.
 */
export function removeFromCart(productId) {
  const id = Number(productId);
  saveCart(getCart().filter((item) => item.productId !== id));
}

/**
 * Líneas "ricas": cada una con el producto completo y su subtotal.
 * Las líneas de productos borrados se descartan para no romper la pantalla.
 * @returns {Array<{product:Object, qty:number, lineTotal:number}>}
 */
export function getCartLines() {
  const lines = [];
  for (const entry of getCart()) {
    const product = findProduct(entry.productId);
    // Ignora productos borrados para no acceder a sus propiedades inexistentes.
    if (!product) continue;
    lines.push({ product, qty: entry.qty, lineTotal: product.price * entry.qty });
  }
  return lines;
}

/**
 * Totales del carrito, con el descuento del combo.
 * @returns {{subtotal:number, discount:number, total:number, hasCombo:boolean, totalItems:number}}
 */
export function getCartSummary() {
  const lines = getCartLines();
  const subtotal = lines.reduce((sum, line) => sum + line.lineTotal, 0);
  const totalItems = lines.reduce((sum, line) => sum + line.qty, 0);
  const hasGym = lines.some((line) => line.product.rubro === 'gimnasio');
  const hasRotiseria = lines.some((line) => line.product.rubro === 'rotiseria');
  const hasCombo = hasGym && hasRotiseria;
  const discount = hasCombo ? Math.round(subtotal * COMBO_DISCOUNT_RATE) : 0;
  return { subtotal, discount, total: subtotal - discount, hasCombo, totalItems };
}
