/**
 * header.js — ENCABEZADO de todas las páginas: logo, menú, rol, carrito, tema y menú móvil.
 *
 * Responsabilidad única: dibujar el header dentro de #site-header y conectar su menú móvil.
 * Los links salen de nav-items.js, así que el menú depende del rol y no de este archivo.
 */

// Importamos la regla compartida de enlaces para evitar duplicar permisos de interfaz.
import { getNavItems } from './nav-items.js';
import { setupThemeToggle } from '../utils/theme.js';
import { html, raw } from '../utils/html.js';
import { badge } from './badge.js';

/**
 * Etiqueta de rol para que la persona sepa con qué tipo de cuenta entró.
 * Sólo texto fijo: no inserta datos del usuario, así no hace falta escapar.
 * @param {{isAuthenticated:boolean, role:string}} user - Sesión actual.
 * @returns {string} HTML del badge, o cadena vacía para visitantes.
 */
function roleBadge(user) {
  // Un visitante no tiene insignia; devolver texto vacío evita dibujarla.
  if (!user.isAuthenticated) return '';
  return user.role === 'admin'
    ? badge('accent', 'Administrador', 'navbar__role')
    : badge('info', 'Cliente', 'navbar__role');
}

/**
 * Genera el HTML de un link del menú de escritorio.
 * Si el link corresponde a la página actual, lo marca con la clase activa
 * y con aria-current="page" (para lectores de pantalla).
 *
 * @param {Object} item - Item devuelto por getNavItems().
 * @param {string} activePage - Página actual.
 * @returns {SafeHtml} Elemento <li> ya escapado.
 */
function renderDesktopLink(item, activePage) {
  const isActive = item.activeFor.includes(activePage);
  const classes = `navbar__link${isActive ? ' navbar__link--active' : ''}`;
  const ariaCurrent = isActive ? raw(' aria-current="page"') : '';
  return html`<li><a href="${item.href}" class="${classes}" ${ariaCurrent}>${item.label}</a></li>`;
}

/* ═════════════════════════════════════════════════════════════════════════
 * ENCABEZADO (NAVBAR)
 * ═════════════════════════════════════════════════════════════════════════ */

/**
 * Dibuja el encabezado dentro de <header id="site-header">.
 * Incluye: logo, menú de escritorio, icono del carrito y botón hamburguesa (móvil).
 *
 * @param {Object} options
 * @param {string} options.activePage - Página actual, para resaltar su link.
 * @param {string} options.prefix - Ruta hacia la raíz.
 * @param {string} options.pages - Carpeta de las páginas internas.
 * @param {Object} options.user - Usuario actual.
 */
export function renderHeader({ activePage, prefix, pages, user }) {
  const headerEl = document.getElementById('site-header');
  if (!headerEl) return; // esta página no tiene encabezado

  const items = getNavItems({ prefix, pages, user });

  headerEl.innerHTML = html`
    <div class="container navbar__inner">
      <a
        href="${prefix}index.html"
        class="navbar__brand"
        aria-label="Curl & Milanesa — Ir al catálogo"
      >
        <img
          class="navbar__logo-img"
          src="${prefix}assets/logo-curl-milanesa.png"
          alt="Logo Curl & Milanesa"
          width="38"
          height="38"
        />
        <span class="navbar__title">CURL &amp; MILANESA</span>
      </a>

      <!-- Menú de escritorio (visible desde 768 px, ver navbar.css) -->
      <nav class="navbar__nav" aria-label="Navegación principal">
        <ul class="navbar__links">
          ${items.filter((i) => i.desktop).map((i) => renderDesktopLink(i, activePage))}
        </ul>
      </nav>

      <div class="navbar__actions">
        ${roleBadge(user)}
        <!-- Botón de tema claro/oscuro. Los dos iconos existen y el CSS muestra uno según data-theme. -->
        <button type="button" class="navbar__theme-btn" id="theme-toggle" aria-label="Cambiar tema">
          <!-- Icono de luna: se ve en tema claro (invita a pasar a oscuro). -->
          <svg
            class="navbar__theme-icon navbar__theme-icon--moon"
            viewBox="0 0 24 24"
            width="20"
            height="20"
            fill="none"
            stroke="currentColor"
            stroke-width="2"
            aria-hidden="true"
          >
            <path d="M21 12.8A9 9 0 1 1 11.2 3a7 7 0 0 0 9.8 9.8z"></path>
          </svg>
          <!-- Icono de sol: se ve en tema oscuro (invita a pasar a claro). -->
          <svg
            class="navbar__theme-icon navbar__theme-icon--sun"
            viewBox="0 0 24 24"
            width="20"
            height="20"
            fill="none"
            stroke="currentColor"
            stroke-width="2"
            aria-hidden="true"
          >
            <circle cx="12" cy="12" r="4"></circle>
            <path
              d="M12 2v2M12 20v2M4.93 4.93l1.41 1.41M17.66 17.66l1.41 1.41M2 12h2M20 12h2M4.93 19.07l1.41-1.41M17.66 6.34l1.41-1.41"
            ></path>
          </svg>
        </button>
        <!-- Icono del carrito: el número lo rellena updateCartBadge() -->
        <a href="${pages}carrito/carrito.html" class="navbar__cart-btn" aria-label="Ver tu carrito">
          <svg
            viewBox="0 0 24 24"
            width="20"
            height="20"
            fill="none"
            stroke="currentColor"
            stroke-width="2"
            aria-hidden="true"
          >
            <circle cx="9" cy="21" r="1"></circle>
            <circle cx="20" cy="21" r="1"></circle>
            <path d="M1 1h4l2.68 13.39a2 2 0 0 0 2 1.61h9.72a2 2 0 0 0 2-1.61L23 6H6"></path>
          </svg>
          <span class="navbar__cart-badge" id="navbar-cart-count" aria-live="polite">0</span>
        </a>
        <!-- Botón hamburguesa: sólo se ve en móvil. Abre/cierra #mobile-menu. -->
        <button
          type="button"
          class="navbar__toggle"
          id="navbar-toggle"
          aria-expanded="false"
          aria-controls="mobile-menu"
          aria-label="Abrir menú"
        >
          <svg
            viewBox="0 0 24 24"
            width="22"
            height="22"
            fill="none"
            stroke="currentColor"
            stroke-width="2"
            aria-hidden="true"
          >
            <line x1="3" y1="6" x2="21" y2="6"></line>
            <line x1="3" y1="12" x2="21" y2="12"></line>
            <line x1="3" y1="18" x2="21" y2="18"></line>
          </svg>
        </button>
      </div>
    </div>

    <!-- Panel del menú móvil. Empieza oculto (atributo hidden). -->
    <nav class="navbar__mobile-panel" id="mobile-menu" aria-label="Menú móvil" hidden>
      <ul class="container navbar__mobile-list">
        ${items
          .filter((i) => i.mobile)
          .map(
            (i) =>
              html`<li>
                <a href="${i.href}" class="navbar__mobile-link">${i.mobileLabel || i.label}</a>
              </li>`,
          )}
      </ul>
    </nav>
  `;

  setupMobileMenu();
  setupThemeToggle(); // conecta el botón recién dibujado
}

/**
 * Conecta el botón hamburguesa con el panel móvil.
 * Comportamiento:
 *   - Clic en el botón → abre o cierra el panel.
 *   - Clic en un link del panel → cierra el panel.
 *   - Tecla Escape → cierra el panel y devuelve el foco al botón.
 */
function setupMobileMenu() {
  const toggle = document.getElementById('navbar-toggle');
  const menu = document.getElementById('mobile-menu');
  // Evitamos conectar eventos si falta cualquiera de los dos elementos.
  if (!toggle || !menu) return;

  /**
   * Abre o cierra el menú y actualiza los atributos de accesibilidad.
   * @param {boolean} open - true para abrir, false para cerrar.
   */
  const setOpen = (open) => {
    toggle.setAttribute('aria-expanded', String(open));
    toggle.setAttribute('aria-label', open ? 'Cerrar menú' : 'Abrir menú');
    menu.hidden = !open;
  };

  toggle.addEventListener('click', () => {
    setOpen(toggle.getAttribute('aria-expanded') !== 'true');
  });

  menu.addEventListener('click', (e) => {
    if (e.target.closest('a')) setOpen(false);
  });

  document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape' && !menu.hidden) {
      setOpen(false);
      toggle.focus();
    }
  });
}
