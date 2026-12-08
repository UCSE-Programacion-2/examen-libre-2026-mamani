/**
 * footer.js — PIE DE PÁGINA compartido.
 *
 * Responsabilidad única: dibujar #site-footer. El link de cuenta y los links de
 * administración dependen del rol (ver nav-items.js).
 */

import { accountItem } from './nav-items.js';
import { html } from '../utils/html.js';

/* ═════════════════════════════════════════════════════════════════════════
 * PIE DE PÁGINA
 * ═════════════════════════════════════════════════════════════════════════ */

/**
 * Dibuja el pie dentro de <footer id="site-footer">: marca, dirección,
 * horarios, enlaces rápidos, accesos a pantallas de error y datos legales.
 *
 * @param {Object} options
 * @param {string} options.prefix - Ruta hacia la raíz.
 * @param {string} options.pages - Carpeta de las páginas internas.
 */
export function renderFooter({ prefix, pages, user }) {
  const footerEl = document.getElementById('site-footer');
  if (!footerEl) return;

  const cuenta = accountItem({ pages, user });
  const accountLink = html`<li>
    <a href="${cuenta.href}" class="footer__link"
      >${user.isAuthenticated ? 'Mi cuenta y pedidos' : 'Ingresar'}</a
    >
  </li>`;
  const adminLinks =
    user.isAuthenticated && user.role === 'admin'
      ? html`<li>
            <a href="${pages}admin-inventario/admin-inventario.html" class="footer__link"
              >Panel de inventario</a
            >
          </li>
          <li>
            <a href="${pages}admin-ventas/admin-ventas.html" class="footer__link"
              >Backoffice de ventas</a
            >
          </li>`
      : '';

  footerEl.innerHTML = html`
    <div class="container">
      <div class="footer__grid">
        <!-- Columna 1: marca y dirección -->
        <div class="footer__col">
          <a href="${prefix}index.html" class="navbar__brand footer__brand">
            <img
              class="navbar__logo-img"
              src="${prefix}assets/logo-curl-milanesa.png"
              alt="Logo Curl & Milanesa"
              width="32"
              height="32"
            />
            <span class="navbar__title">CURL &amp; MILANESA</span>
          </a>
          <p class="footer__text">
            Av. Senador Pérez 482, San Salvador de Jujuy, Argentina. Gimnasio de barrio y rotisería
            de minutas proteicas.
          </p>
        </div>

        <!-- Columna 2: horarios de atención -->
        <div class="footer__col">
          <h2 class="footer__heading">HORARIOS</h2>
          <ul class="footer__list">
            <li class="footer__item">Gimnasio: Lun a Sáb · 07:00 a 22:30 hs</li>
            <li class="footer__item">Rotisería: Lun a Sáb · 11:30 a 15:00 y 19:30 a 23:00 hs</li>
          </ul>
        </div>

        <!-- Columna 3: enlaces rápidos a las secciones del sitio -->
        <div class="footer__col">
          <h2 class="footer__heading">ENLACES RÁPIDOS</h2>
          <ul class="footer__list">
            <li><a href="${prefix}index.html" class="footer__link">Catálogo principal</a></li>
            <li>
              <a href="${pages}carrito/carrito.html" class="footer__link">Mi carrito y Combo</a>
            </li>
            ${accountLink} ${adminLinks}
          </ul>
        </div>
      </div>

      <!-- Línea final: copyright y token de autoría del proyecto -->
      <div class="footer__bottom">
        <p class="footer__legal">
          &copy; 2026 Curl &amp; Milanesa — San Salvador de Jujuy, Argentina. Todos los derechos
          reservados.
        </p>
        <p class="footer__legal">Precios expresados en Pesos Argentinos (ARS).</p>
      </div>
    </div>
  `;
}
