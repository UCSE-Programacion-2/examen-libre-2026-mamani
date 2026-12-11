/**
 * product.js — LÓGICA DE LA FICHA DE PRODUCTO (pages/producto.html?id=N).
 *
 * Flujo:
 *   1. Lee el id de la URL (?id=3) y busca el producto.
 *   2. Si no existe, muestra un error 404 dentro de la página.
 *   3. Si existe, dibuja la ficha: migas de pan, imagen, precio, macros y stepper de cantidad.
 *   4. El stepper (− / +) ajusta la cantidad entre 1 y el stock; el botón suma al carrito.
 */

import { CATEGORY_LABELS, RUBRO_LABELS } from '../../api/data.js';
import { findProduct, fetchProduct, refreshProducts } from '../../api/products.js';
import { addToCart } from '../../api/cart.js';
import { formatARS, resolveImgPath } from '../../utils/utils.js';
import { html } from '../../utils/html.js';
import { initLayout } from '../../components/layout.js';
import { updateCartBadge } from '../../components/cart-badge.js';
import { showToast } from '../../components/toast.js';

// isSubpage:true porque esta página está dentro de /pages.
initLayout({ activePage: 'catalogo', isSubpage: true });

/* ── Lectura del id desde la URL ─────────────────────────────────────── */

/**
 * URLSearchParams interpreta la parte "?clave=valor" de la dirección.
 * Ejemplo: "?id=3" → params.get('id') === '3'.
 */
const params = new URLSearchParams(window.location.search);
/** Id numérico pedido en la URL. Si falta, usamos 1 como respaldo. */
const productId = Number(params.get('id') || 1);
/** Producto de la ficha. Se completa en init() desde la API; undefined si no existe. */
let product;

/* ── Referencias al DOM ──────────────────────────────────────────────── */

/** Nav de migas de pan ("Inicio › Rotisería › Producto"). */
const breadcrumb = document.getElementById('detail-breadcrumb');
/** Contenedor principal donde se dibuja la ficha o el error. */
const container = document.getElementById('product-detail-container');

/**
 * Dibuja la pantalla de "producto no encontrado" (error 404 dentro de la página).
 */
function renderNotFound() {
  breadcrumb.innerHTML = `<a href="../../../index.html" class="breadcrumb__link">Inicio</a> <span>›</span> <span class="breadcrumb__current">Producto no encontrado</span>`;
  container.innerHTML = `
    <article class="card error-state">
      <div class="error-state__icon-wrap error-state__icon-wrap--error" aria-hidden="true">!</div>
      <span class="badge badge--error">Error 404</span>
      <p class="error-state__code error-state__code--primary">404</p>
      <h1 class="error-state__title">Producto no encontrado</h1>
      <p class="error-state__description">El plato o pase que buscás ya no está disponible o cambió de enlace.</p>
      <div class="error-state__actions"><a href="../../../index.html" class="button button--primary">Volver al catálogo</a></div>
    </article>`;
}

/**
 * Devuelve el bloque de datos destacados (macros o datos del pase).
 * - Rotisería: proteína, calorías y porción.
 * - Gimnasio: tipo/duración, stock y modalidad.
 *
 * @param {Object} p - Producto a mostrar.
 * @returns {SafeHtml} Bloque .macros-box ya escapado.
 */
function macrosTemplate(p) {
  if (p.rubro === 'rotiseria') {
    return html` <div class="macros-box">
      <div>
        <p class="macros-box__val">${Number(p.proteinasGramos)}g</p>
        <p class="macros-box__label">Proteínas</p>
      </div>
      <div>
        <p class="macros-box__val">${Number(p.caloriasAprox)}</p>
        <p class="macros-box__label">Calorías (kcal)</p>
      </div>
      <div>
        <p class="macros-box__val">${p.porcionOTipo}</p>
        <p class="macros-box__label">Porción</p>
      </div>
    </div>`;
  }
  return html` <div class="macros-box">
    <div>
      <p class="macros-box__val">${p.porcionOTipo}</p>
      <p class="macros-box__label">Tipo / Duración</p>
    </div>
    <div>
      <p class="macros-box__val">${Number(p.stock)}</p>
      <p class="macros-box__label">Stock disponible</p>
    </div>
    <div>
      <p class="macros-box__val">Retiro local</p>
      <p class="macros-box__label">Modalidad</p>
    </div>
  </div>`;
}

/**
 * Dibuja la ficha completa del producto y conecta su stepper y su botón de compra.
 *
 * @param {Object} p - Producto encontrado.
 */
function renderProduct(p) {
  // Etiquetas legibles y nombre escapado (evita HTML inyectado desde el inventario).
  const rubroLabel = RUBRO_LABELS[p.rubro] || p.rubro;
  const catLabel = CATEGORY_LABELS[p.category] || p.category;
  // html`` escapa el nombre: no se interpreta como etiquetas HTML.
  const nombre = p.name;
  // Sin unidades se deshabilita la compra; cambiar el límite afecta esa decisión.
  const agotado = p.stock <= 0;

  breadcrumb.innerHTML = html` <a href="../../../index.html" class="breadcrumb__link">Inicio</a>
    <span>›</span> <span>${rubroLabel}</span> <span>›</span>
    <span class="breadcrumb__current">${nombre}</span>`;

  container.innerHTML = html` <div class="product-detail">
    <figure>
      <img
        class="product-detail__img"
        src="${resolveImgPath(p.image, true)}"
        alt="${nombre}"
        width="640"
        height="480"
      />
    </figure>

    <article class="card">
      <!-- Etiquetas: rubro, categoría y proteína -->
      <div class="product-detail__badges">
        <span class="badge badge--neutral">${rubroLabel} · ${catLabel}</span>
        ${
          p.proteinasGramos > 0
            ? html`<span class="badge badge--accent">${Number(p.proteinasGramos)}g proteína</span>`
            : ''
        }
      </div>

      <h1>${nombre}</h1>
      <p class="product-detail__price">${formatARS(p.price)}</p>
      <p class="product-detail__desc">${p.description}</p>
      ${macrosTemplate(p)}

      <!-- Stepper de cantidad: − y + cambian qty; el valor se muestra en #qty-val -->
      <div class="product-detail__qty">
        <span class="form-field__label">Cantidad:</span>
        <div class="stepper" role="group" aria-label="Cantidad">
          <button type="button" class="stepper__btn" id="qty-minus" aria-label="Quitar una unidad">
            −
          </button>
          <span class="stepper__value" id="qty-val" aria-live="polite">1</span>
          <button type="button" class="stepper__btn" id="qty-plus" aria-label="Sumar una unidad">
            +
          </button>
        </div>
      </div>

      <!-- Botón de compra: si no hay stock queda deshabilitado -->
      <button
        type="button"
        class="button button--primary button--lg button--full"
        id="add-btn"
        ${agotado ? 'disabled' : ''}
      >
        ${agotado ? 'Sin stock por ahora' : `Agregar al carrito — ${formatARS(p.price)}`}
      </button>

      <div class="combo-alert">
        ★ Combo Pump &amp; Mila: sumá 1 producto de
        ${p.rubro === 'rotiseria' ? 'Gimnasio' : 'Rotisería'} y obtené 10% OFF automático.
      </div>
    </article>
  </div>`;

  wireQuantityControls(p, agotado);
}

/**
 * Conecta el stepper de cantidad y el botón "Agregar al carrito".
 * Mantiene la variable `qty` (cantidad elegida) y la sincroniza con la pantalla.
 *
 * @param {Object} p - Producto que se está mostrando.
 * @param {boolean} agotado - true si no hay stock (el botón ya viene deshabilitado).
 */
function wireQuantityControls(p, agotado) {
  /** Cantidad que el usuario quiere comprar. Empieza en 1. */
  let qty = 1;

  // Guarda referencias a los IDs de la plantilla para actualizar y conectar el stepper.
  const qtyVal = document.getElementById('qty-val');
  const qtyMinus = document.getElementById('qty-minus');
  const qtyPlus = document.getElementById('qty-plus');
  const addBtn = document.getElementById('add-btn');

  /**
   * Refleja `qty` en la pantalla: número, precio total y límites de los botones.
   * Deshabilita "−" en 1 y "+" al llegar al stock disponible.
   */
  const sync = () => {
    qtyVal.textContent = String(qty);
    if (!agotado) {
      addBtn.textContent = `Agregar al carrito — ${formatARS(p.price * qty)}`;
    }
    // Los límites impiden bajar de una unidad o superar el stock de p.
    qtyMinus.disabled = qty <= 1;
    qtyPlus.disabled = qty >= p.stock;
  };

  qtyMinus.addEventListener('click', () => {
    if (qty > 1) {
      qty--;
      sync();
    }
  });
  qtyPlus.addEventListener('click', () => {
    if (qty < p.stock) {
      qty++;
      sync();
    }
  });

  addBtn.addEventListener('click', () => {
    const added = addToCart(p.id, qty);
    updateCartBadge();
    showToast(
      added
        ? `✔ Agregaste ${qty}× "${p.name}" al carrito`
        : 'Ya tenés en el carrito todo el stock disponible.',
      { variant: added ? 'success' : 'error' },
    );
  });

  sync(); // primer ajuste de estados al dibujar
}

/* ── Arranque de la página ───────────────────────────────────────────── */

/**
 * Carga el producto desde la API (caché primero, luego consulta directa) y dibuja la ficha.
 * Si la API falla, muestra el motivo dentro de la página en lugar de un 404 engañoso.
 */
async function init() {
  try {
    await refreshProducts();
    product = findProduct(productId) ?? (await fetchProduct(productId));
  } catch (err) {
    container.innerHTML = html`<p class="product-detail__error">${err.message}</p>`;
    return;
  }
  if (product) {
    renderProduct(product);
  } else {
    renderNotFound();
  }
}

init();
