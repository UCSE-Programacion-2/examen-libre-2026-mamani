/**
 * layout.js — ORQUESTADOR del diseño compartido de todas las páginas.
 *
 * Este archivo sólo coordina. Cada parte vive en su módulo:
 *   header.js        → encabezado y menú móvil (depende del rol vía nav-items.js)
 *   footer.js        → pie de página
 *   cart-badge.js    → contador del carrito
 *   toast.js         → notificaciones breves
 *   access.js        → control de acceso de administración (requireAdmin)
 *   theme.js         → modo claro/oscuro
 *   error-handler.js → errores globales y aviso de conexión
 *   animations.js    → revelado al scroll y botón "volver arriba"
 *
 * Cada página llama a initLayout() una vez, al empezar su script.
 */

import { getUser } from '../api/session.js';
import { applyTheme, getCurrentTheme } from '../utils/theme.js';
import { renderHeader } from './header.js';
import { renderFooter } from './footer.js';
import { updateCartBadge } from './cart-badge.js';
import { showToast } from './toast.js';
import { installGlobalErrorHandlers } from '../utils/error-handler.js';
import { revealOnScroll, initBackToTop } from '../utils/animations.js';

/**
 * Inicializa encabezado, pie, contador del carrito y comportamientos generales.
 *
 * @param {Object} [options={}]
 * @param {string} [options.activePage='catalogo'] - Página actual, para resaltar su link.
 * @param {boolean} [options.isSubpage=false] - true si la página está dentro de /pages.
 */
export function initLayout({ activePage = 'catalogo', isSubpage = false } = {}) {
  const prefix = isSubpage ? '../../../' : '';
  const pages = isSubpage ? '../' : 'src/views/';
  const user = getUser();

  // Primero el tema, para no dibujar un instante con el tema equivocado.
  applyTheme(getCurrentTheme());

  renderHeader({ activePage, prefix, pages, user });
  renderFooter({ prefix, pages, user });
  updateCartBadge();

  installGlobalErrorHandlers(showToast);
  initBackToTop();
  revealOnScroll();
}
