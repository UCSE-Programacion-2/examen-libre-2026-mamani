/**
 * cart-badge.js — CONTADOR del carrito en el encabezado.
 *
 * Responsabilidad única: escribir la cantidad de unidades en el icono del carrito.
 */

import { getCartSummary } from '../api/cart.js';

/**
 * Actualiza el número rojo/ámbar del icono del carrito con la cantidad total de unidades.
 * Se llama al cargar cada página y después de cada cambio en el carrito.
 */
export function updateCartBadge() {
  const badge = document.getElementById('navbar-cart-count');
  if (badge) badge.textContent = String(getCartSummary().totalItems);
}
