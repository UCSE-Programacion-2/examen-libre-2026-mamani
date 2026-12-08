/**
 * catalog.js — LÓGICA DE LA PÁGINA PRINCIPAL (index.html).
 *
 * Responsabilidades:
 *   0. Cargar el catálogo desde la API antes de dibujarlo.
 *   1. Leer los filtros del formulario (rubro, categoría, proteína mínima, precio máximo).
 *   2. Filtrar la lista de productos según esos filtros.
 *   3. Dibujar las tarjetas de producto (o un mensaje si no hay resultados).
 *   4. Agregar productos al carrito desde el botón "Agregar al carrito".
 *
 * Flujo general: cada cambio en un filtro llama a render(), que vuelve a dibujar todo.
 */

import { CATEGORY_LABELS, RUBRO_LABELS } from '../../api/data.js';
import { getProducts, refreshProducts } from '../../api/products.js';
import { addToCart } from '../../api/cart.js';
import { formatARS, resolveImgPath } from '../../utils/utils.js';
import { html } from '../../utils/html.js';
import { initLayout } from '../../components/layout.js';
import { updateCartBadge } from '../../components/cart-badge.js';
import { showToast } from '../../components/toast.js';

// 1) Dibujamos encabezado y pie. isSubpage:false porque index.html está en la raíz.
initLayout({ activePage: 'catalogo', isSubpage: false });

/* ── Referencias a elementos del DOM (se buscan una sola vez) ─────────── */

/** Contenedor donde se dibujan las tarjetas de producto. */
const grid = document.getElementById('product-grid');
/** Texto "N productos" que se muestra encima del listado. */
const countEl = document.getElementById('catalog-count');

/**
 * Lee el valor actual de los controles de filtro y devuelve un objeto con criterios.
 * Los valores vacíos o "Todos" se traducen a "sin filtro" (0 o texto neutro).
 *
 * @returns {{rubro:string, categoria:string, minProteina:number, maxPrecio:number}}
 */
function readFilters() {
  return {
    rubro: document.getElementById('filter-rubro').value, // "Todos" | "rotiseria" | "gimnasio"
    categoria: document.getElementById('filter-categoria').value, // "Todas" | clave de categoría
    minProteina: Number(document.getElementById('filter-proteina').value || 0),
    maxPrecio: Number(document.getElementById('filter-precio').value || 0),
  };
}

/**
 * Indica si un producto cumple todos los filtros activos.
 *
 * @param {Object} product - Producto del inventario.
 * @param {ReturnType<typeof readFilters>} filters - Criterios actuales.
 * @returns {boolean} true si el producto se muestra.
 */
function matchesFilters(product, filters) {
  if (filters.rubro !== 'Todos' && product.rubro !== filters.rubro) return false;
  if (filters.categoria !== 'Todas' && product.category !== filters.categoria) return false;
  if (filters.minProteina > 0 && product.proteinasGramos < filters.minProteina) return false;
  if (filters.maxPrecio > 0 && product.price > filters.maxPrecio) return false;
  return true;
}

/**
 * Dibuja una tarjeta de producto como texto HTML.
 * Todo dato que viene del inventario se escapa solo: html`` escapa cada interpolacion.
 *
 * @param {Object} p - Producto a dibujar.
 * @returns {string} HTML de la tarjeta <article>.
 */
function productCardTemplate(p) {
  const agotado = p.stock <= 0; // true si no queda unidad para vender
  const rubro = RUBRO_LABELS[p.rubro] || p.rubro; // nombre legible del rubro
  const categoria = CATEGORY_LABELS[p.category] || p.category;

  // html`` escapa cada ${...}: el nombre puede venir de un formulario.
  return html` <article class="product-card${agotado ? ' product-card--agotado' : ''}">
    <div class="product-card__media">
      <img
        class="product-card__img"
        src="${resolveImgPath(p.image, false)}"
        alt="${p.name}"
        loading="lazy"
        width="400"
        height="300"
      />
      ${
        p.proteinasGramos > 0
          ? html`<span class="badge badge--accent product-card__badge"
              >${p.proteinasGramos}g proteína</span
            >`
          : ''
      }
    </div>
    <div class="product-card__body">
      <div><span class="badge badge--neutral">${rubro} · ${categoria}</span></div>
      <h3 class="product-card__title">${p.name}</h3>
      <p class="product-card__meta">${p.porcionOTipo} · Stock: ${Number(p.stock)}</p>
      ${
        p.stock <= 3
          ? html`<span class="badge badge--error" data-tooltip="Quedan ${Number(p.stock)} unidades"
              >${agotado ? 'Agotado' : 'Stock bajo'}</span
            >`
          : ''
      }
      <p class="product-card__price">${formatARS(p.price)}</p>
      <div class="product-card__actions">
        ${
          agotado
            ? html`<span class="badge badge--error">Agotado</span>`
            : html`<button
                type="button"
                class="button button--primary button--sm"
                data-add="${p.id}"
              >
                Agregar al carrito
              </button>`
        }
        <a
          href="src/views/producto/producto.html?id=${p.id}"
          class="button button--outline button--sm"
          >Ver ficha</a
        >
      </div>
    </div>
  </article>`;
}

/**
 * Dibuja el mensaje "no hay resultados" con un botón para limpiar filtros.
 */
function renderEmptyState() {
  grid.innerHTML = html` <div class="card empty-state catalog-empty-state">
    <h3>No encontramos productos con esos filtros</h3>
    <button type="button" class="button button--outline" id="empty-reset">Limpiar filtros</button>
  </div>`;
  // Al hacer clic limpia los filtros; ?. evita fallar si el botón no aparece.
  document.getElementById('empty-reset')?.addEventListener('click', resetFilters);
}

/**
 * Función principal de dibujo: aplica filtros, actualiza el contador y pinta las tarjetas.
 * Se llama al cargar la página y cada vez que cambia un filtro.
 */
function render() {
  const products = getProducts();
  const filters = readFilters();
  const filtered = products.filter((p) => matchesFilters(p, filters));

  countEl.textContent = `${filtered.length} ${filtered.length === 1 ? 'producto' : 'productos'}`;

  // Sin coincidencias muestra el estado vacío y evita reemplazarlo por una lista vacía.
  if (filtered.length === 0) {
    renderEmptyState();
    return;
  }

  grid.innerHTML = filtered.map(productCardTemplate).join('');
}

/**
 * Vuelve todos los filtros a su valor inicial y redibuja.
 */
function resetFilters() {
  document.getElementById('filter-rubro').value = 'Todos';
  document.getElementById('filter-categoria').value = 'Todas';
  document.getElementById('filter-proteina').value = '0';
  document.getElementById('filter-precio').value = '';
  render();
}

/* ── Eventos ─────────────────────────────────────────────────────────── */

['filter-rubro', 'filter-categoria', 'filter-proteina', 'filter-precio'].forEach((id) => {
  document.getElementById(id)?.addEventListener('input', render);
});
document.getElementById('filter-reset-btn')?.addEventListener('click', resetFilters);

grid.addEventListener('click', (e) => {
  const btn = e.target.closest('[data-add]'); // busca el botón más cercano con data-add
  if (!btn) return;

  const added = addToCart(Number(btn.dataset.add), 1);
  updateCartBadge();
  showToast(added ? 'Producto agregado al carrito.' : 'No hay más stock de este producto.');
});

grid.innerHTML = Array.from(
  { length: 6 },
  () =>
    '<div class="skeleton-card" aria-hidden="true"><div class="skeleton-card__media"></div><div class="skeleton-card__line"></div><div class="skeleton-card__line"></div></div>',
).join('');
/** Carga el catálogo desde la API antes de dibujarlo; si falla, muestra el motivo en un aviso. */
async function loadCatalog() {
  try {
    await refreshProducts();
  } catch (err) {
    showToast(err.message);
  }
  render();
}

requestAnimationFrame(() => requestAnimationFrame(loadCatalog));
