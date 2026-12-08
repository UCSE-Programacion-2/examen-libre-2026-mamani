/**
 * badge.js: insignias de texto (.badge) con variante de color.
 * Escapa el texto por defecto: sirve para datos que vienen del usuario.
 */

import { html } from '../utils/html.js';
import { ORDER_STATUS } from '../api/data.js';

/**
 * @param {'accent'|'info'|'success'|'warning'|'error'|'neutral'} variant - Color de la insignia.
 * @param {string} text - Texto visible (se escapa).
 * @param {string} [extraClass=''] - Clase adicional opcional.
 * @returns {SafeHtml}
 */
export function badge(variant, text, extraClass = '') {
  const extra = extraClass ? ` ${extraClass}` : '';
  return html`<span class="badge badge--${variant}${extra}">${text}</span>`;
}

/**
 * Variante de color según el estado de un pedido.
 * Retirado = verde; Listo para retirar = ámbar (el cliente tiene que pasar); resto = neutro.
 * @param {string} status - Estado del pedido (ORDER_STATUS).
 * @returns {SafeHtml}
 */
export function statusBadge(status) {
  if (status === ORDER_STATUS.PICKED_UP) return badge('success', status);
  if (status === ORDER_STATUS.READY) return badge('warning', status);
  return badge('neutral', status);
}
