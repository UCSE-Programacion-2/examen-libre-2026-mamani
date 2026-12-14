/**
 * cart.js — carrito del navegador: líneas { productId, qty } en localStorage.
 *
 * El precio y el nombre se leen siempre del catálogo en caché, nunca se guardan en el carrito.
 * El descuento del combo se calcula aquí solo para mostrarlo; al confirmar, la API recalcula y manda el total final.
 */

import { KEYS, readJson, writeJson } from './json-store.js';
import { findProduct } from './products.js';

/**
 * Descuento del combo "Pump & Mila": 10 % si hay un producto de gimnasio y uno de rotisería.
 * Debe coincidir con la regla del backend (CartPricing).
 */
export const COMBO_DISCOUNT_RATE = 0.1;

/**
 * Líneas crudas del carrito.
 * @returns {Array<{productId:number, qty:number}>}
 */
export function getCart() {
  return readJson(KEYS.CART, []);
}

/**
 * Reemplaza el carrito completo.
 * @param {Array<{productId:number, qty:number}>} cart
 */
export function saveCart(cart) {
  writeJson(KEYS.CART, cart);
  // Avisa al contador del encabezado sin acoplar este módulo a la UI.
  globalThis.window?.dispatchEvent(new Event('cart:changed'));
}

/**
 * Suma unidades de un producto sin pasar el stock del caché.
 * @param {number|string} productId
 * @param {number} [qty=1]
 * @returns {boolean} true si la cantidad subió.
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
  const after = cart.find((item) => item.productId === id).qty;
  return after > before;
}

/**
 * Fija la cantidad exacta de una línea. 0 o menos la elimina; no supera el stock del caché.
 * @param {number} productId
 * @param {number} qty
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
 * Quita un producto del carrito.
 * @param {number} productId
 */
export function removeFromCart(productId) {
  const id = Number(productId);
  saveCart(getCart().filter((item) => item.productId !== id));
}

/**
 * Líneas con el producto completo y su subtotal. Descarta productos que ya no existen en el catálogo.
 * @returns {Array<{product:Object, qty:number, lineTotal:number}>}
 */
export function getCartLines() {
  const lines = [];
  for (const entry of getCart()) {
    const product = findProduct(entry.productId);
    if (!product) continue;
    lines.push({ product, qty: entry.qty, lineTotal: product.price * entry.qty });
  }
  return lines;
}

/**
 * Totales para mostrar. El descuento replica Math.round del backend (mitad hacia arriba en JavaScript).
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
