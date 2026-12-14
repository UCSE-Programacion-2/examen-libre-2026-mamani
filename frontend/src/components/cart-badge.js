/**
 * cart-badge.js — CONTADOR del carrito en el encabezado.
 *
 * Responsabilidad única: escribir la cantidad de unidades en el icono del carrito.
 */

import { getCart } from '../api/cart.js';

/**
 * Actualiza el número rojo/ámbar del icono del carrito con la cantidad total de unidades.
 * Cuenta las líneas guardadas (no depende del caché de productos, que cada página carga distinto).
 * Se recalcula al cargar la página y en cada evento `cart:changed` que emite saveCart().
 */
export function updateCartBadge() {
  const badge = document.getElementById('navbar-cart-count');
  if (badge) badge.textContent = String(getCart().reduce((sum, line) => sum + line.qty, 0));
}

// ponytail: un listener global cubre todas las vistas; si hay muchos suscriptores, pasar a un store observable.
window.addEventListener('cart:changed', updateCartBadge);
