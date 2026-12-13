/**
 * catalog.js — LÓGICA DE LA PÁGINA PRINCIPAL (index.html).
 *
 * Responsabilidades:
 *   0. Pedir cada página del catálogo a la API con los filtros y el orden elegidos.
 *   1. Dibujar las tarjetas de producto (o un mensaje si no hay resultados).
 *   2. Agregar productos al carrito desde el botón "Agregar al carrito".
 *
 * La búsqueda, los filtros, el orden y la paginación se resuelven en el servidor.
 */

import { CATEGORY_LABELS, RUBRO_LABELS } from '../../api/data.js';
import { fetchCatalogPage, findProduct } from '../../api/products.js';
import { toApiFilters, SORT_OPTIONS } from './catalog-logic.js';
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

const pagination = document.getElementById('catalog-pagination');
const prev = document.getElementById('page-prev');
const next = document.getElementById('page-next');
const status = document.getElementById('page-status');
const query = document.getElementById('filter-query');
const sort = document.getElementById('filter-sort');
let page = 1;
let totalPages = 1;
let requestId = 0;
let searchTimer;

/** Lee los criterios actuales; la API recibe los valores no neutros. */
function readState() {
  return {
    query: query.value,
    rubro: document.getElementById('filter-rubro').value,
    categoria: document.getElementById('filter-categoria').value,
    minProteina: Number(document.getElementById('filter-proteina').value),
    maxPrecio: Number(document.getElementById('filter-precio').value || 0),
    sort: sort.value,
  };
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

/** Pide la página actual y descarta las respuestas de solicitudes anteriores. */
async function load() {
  const currentRequest = ++requestId;
  grid.innerHTML = Array.from(
    { length: 6 },
    () =>
      '<div class="skeleton-card" aria-hidden="true"><div class="skeleton-card__media"></div><div class="skeleton-card__line"></div><div class="skeleton-card__line"></div></div>',
  ).join('');
  pagination.hidden = true;
  try {
    const data = await fetchCatalogPage(toApiFilters(readState(), page));
    if (currentRequest !== requestId) return;
    page = data.page;
    totalPages = data.totalPages;
    countEl.textContent = `${data.totalCount} ${data.totalCount === 1 ? 'producto' : 'productos'}`;
    if (data.totalCount === 0) {
      renderEmptyState();
      return;
    }
    grid.innerHTML = data.items.map(productCardTemplate).join('');
    pagination.hidden = totalPages <= 1;
    status.textContent = `Página ${page} de ${totalPages}`;
    prev.disabled = page === 1;
    next.disabled = page >= totalPages;
  } catch (err) {
    if (currentRequest !== requestId) return;
    showToast(err.message);
    renderEmptyState();
  }
}

/** Vuelve todos los filtros a su valor inicial y consulta la primera página. */
function resetFilters() {
  clearTimeout(searchTimer);
  query.value = '';
  document.getElementById('filter-rubro').value = 'Todos';
  document.getElementById('filter-categoria').value = 'Todas';
  document.getElementById('filter-proteina').value = '0';
  document.getElementById('filter-precio').value = '';
  sort.value = 'default';
  page = 1;
  load();
}

/* ── Eventos ─────────────────────────────────────────────────────────── */

SORT_OPTIONS.forEach((item) => {
  const option = document.createElement('option');
  option.value = item.value;
  option.textContent = item.label;
  sort.appendChild(option);
});
sort.value = 'default';

function filtersChanged() {
  clearTimeout(searchTimer);
  page = 1;
  load();
}
['filter-rubro', 'filter-categoria', 'filter-proteina', 'filter-sort'].forEach((id) => {
  document.getElementById(id).addEventListener('change', filtersChanged);
});
// Búsqueda y precio esperan 300 ms de pausa para no pedir la API en cada tecla.
function debouncedFiltersChanged() {
  clearTimeout(searchTimer);
  searchTimer = setTimeout(filtersChanged, 300);
}
document.getElementById('filter-precio').addEventListener('input', debouncedFiltersChanged);
query.addEventListener('input', debouncedFiltersChanged);
document.getElementById('filter-reset-btn')?.addEventListener('click', resetFilters);

prev.addEventListener('click', () => {
  page -= 1;
  load();
  document.getElementById('catalogo-grid').scrollIntoView({ block: 'start' });
});
next.addEventListener('click', () => {
  page += 1;
  load();
  document.getElementById('catalogo-grid').scrollIntoView({ block: 'start' });
});

grid.addEventListener('click', (e) => {
  const btn = e.target.closest('[data-add]'); // busca el botón más cercano con data-add
  if (!btn) return;

  const added = addToCart(Number(btn.dataset.add), 1);
  updateCartBadge();
  const name = findProduct(Number(btn.dataset.add))?.name;
  showToast(
    added
      ? `✔ ${name ? `"${name}"` : 'Producto'} agregado al carrito`
      : 'No hay más stock de este producto.',
    added ? { variant: 'success' } : { variant: 'error' },
  );
});

load();
