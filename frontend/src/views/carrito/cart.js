/**
 * cart.js — LÓGICA DE LA PÁGINA DEL CARRITO (pages/carrito.html).
 *
 * Responsabilidades:
 *   1. Dibujar las líneas del carrito (producto, precio, cantidad, subtotal).
 *   2. Mostrar el banner del Combo Pump & Mila (activado o cómo activarlo).
 *   3. Cambiar cantidades (+ / −) y eliminar productos.
 *   4. Calcular el resumen (subtotal, descuento, total).
 *   5. Confirmar el pedido (checkout simulado: no cobra nada).
 *
 * Toda la lectura y escritura de datos la hacen cart.js y orders.js. Acá sólo hay presentación y eventos.
 */

import { RUBRO_LABELS } from '../../api/data.js';
import { getCartLines, getCartSummary, setCartQty, removeFromCart } from '../../api/cart.js';
import { placeOrderFromCart } from '../../api/orders.js';
import { getUser } from '../../api/session.js';
import { findProduct, refreshProducts } from '../../api/products.js';
import { formatARS, resolveImgPath } from '../../utils/utils.js';
import { html } from '../../utils/html.js';
import { initLayout } from '../../components/layout.js';
import { updateCartBadge } from '../../components/cart-badge.js';
import { showToast } from '../../components/toast.js';

// isSubpage:true porque esta página está dentro de /pages.
initLayout({ activePage: 'carrito', isSubpage: true });

/* ── Referencias al DOM ──────────────────────────────────────────────── */

/** Contenedor de las tarjetas de cada producto del carrito. */
const listEl = document.getElementById('cart-items-list');
/** Banner superior: avisa si el combo está activo o cómo activarlo. */
const bannerEl = document.getElementById('cart-combo-banner');
/** Tarjeta lateral con el resumen de precios. */
const summaryCard = document.getElementById('cart-summary-card');

/**
 * Dibuja el banner del combo según el resumen del carrito.
 *
 * @param {{hasCombo:boolean}} summary - Resumen calculado por getCartSummary().
 */
function renderComboBanner(summary) {
  bannerEl.innerHTML = summary.hasCombo
    ? `<aside class="promo-banner promo-banner--success">
         <div class="promo-banner__row"><span aria-hidden="true">✔</span>
           <div><p class="promo-banner__title-sm">¡Combo Pump &amp; Mila activado!</p>
           <p class="promo-banner__sub">Estás ahorrando un 10% en tu pedido por combinar Gimnasio + Rotisería.</p></div>
         </div>
         <a href="../../../index.html" class="button button--outline">Sumar producto</a>
       </aside>`
    : `<aside class="promo-banner promo-banner--dark">
         <div class="promo-banner__content">
           <span class="badge badge--accent">COMBO PUMP &amp; MILA</span>
           <p class="promo-banner__text">Sumá al menos 1 producto de Gimnasio + 1 de Rotisería para activar el <strong>10% OFF automático</strong>.</p>
         </div>
         <a href="../../../index.html" class="button button--primary">Seguir comprando</a>
       </aside>`;
}

/**
 * Dibuja una línea del carrito (tarjeta con imagen, controles y subtotal).
 * Los botones llevan data-inc / data-dec / data-rem con el id del producto,
 * que el listener de eventos usa para saber qué tocaron.
 *
 * @param {{product:Object, qty:number, lineTotal:number}} line - Línea devuelta por getCartLines().
 * @returns {SafeHtml} Tarjeta ya escapada.
 */
function cartItemTemplate({ product: p, qty, lineTotal }) {
  const id = p.id;
  const sinMasStock = qty >= p.stock;

  // html`` escapa cada ${...}: nombre y rubro pueden venir de un formulario.
  return html` <article class="card cart-item">
    <div class="cart-item__top">
      <img
        class="cart-item__thumb"
        src="${resolveImgPath(p.image, true)}"
        alt="${p.name}"
        width="64"
        height="64"
        loading="lazy"
      />
      <div class="cart-item__info">
        <span class="badge badge--neutral">${RUBRO_LABELS[p.rubro] || p.rubro}</span>
        <h3 class="cart-item__title">${p.name}</h3>
        <p class="cart-item__unit">${formatARS(p.price)} c/u · ${p.porcionOTipo}</p>
      </div>
    </div>
    <div class="cart-item__controls">
      <div class="stepper" role="group" aria-label="Cantidad de ${p.name}">
        <button type="button" class="stepper__btn" data-dec="${id}" aria-label="Quitar una unidad">
          −
        </button>
        <span class="stepper__value">${qty}</span>
        <button
          type="button"
          class="stepper__btn"
          data-inc="${id}"
          aria-label="Sumar una unidad"
          ${sinMasStock ? 'disabled' : ''}
        >
          +
        </button>
      </div>
      <span class="cart-item__subtotal">${formatARS(lineTotal)}</span>
      <button type="button" class="button button--danger-soft button--sm" data-rem="${id}">
        Eliminar
      </button>
    </div>
  </article>`;
}

/**
 * Función principal de dibujo: arma banner, lista y totales a partir del estado guardado.
 * Se llama al cargar la página y después de cada cambio.
 */
function render() {
  updateCartBadge();

  const lines = getCartLines();
  const summary = getCartSummary();

  if (lines.length === 0) {
    bannerEl.innerHTML = '';
    summaryCard.hidden = true;
    listEl.innerHTML = `
      <article class="card empty-state">
        <h2>Tu carrito está vacío</h2>
        <p class="u-text-secondary u-text-sm">Sumá platos proteicos o pases de gimnasio para activar el Combo Pump &amp; Mila.</p>
        <a href="../../../index.html" class="button button--primary">Ir al catálogo</a>
      </article>`;
    // Evita dibujar los totales y sobrescribir el estado vacío.
    return;
  }

  summaryCard.hidden = false;
  renderComboBanner(summary);
  listEl.innerHTML = lines.map(cartItemTemplate).join('');

  document.getElementById('cart-subtotal').textContent = formatARS(summary.subtotal);
  document.getElementById('cart-discount-row').hidden = !summary.hasCombo;
  document.getElementById('cart-discount').textContent = `-${formatARS(summary.discount)}`;
  document.getElementById('cart-total').textContent = formatARS(summary.total);
}

/* ── Eventos de la lista (delegación) ────────────────────────────────── */

/**
 * Un solo listener en la lista atiende los botones + / − / Eliminar de todas las líneas.
 * Lee la cantidad actual desde los datos (no desde la pantalla) para no depender del DOM.
 */
listEl.addEventListener('click', (e) => {
  const incBtn = e.target.closest('[data-inc]');
  const decBtn = e.target.closest('[data-dec]');
  const remBtn = e.target.closest('[data-rem]');

  if (incBtn) {
    const id = Number(incBtn.dataset.inc);
    const line = getCartLines().find((l) => l.product.id === id);
    if (line) setCartQty(id, line.qty + 1); // setCartQty ya limita al stock
  } else if (decBtn) {
    const id = Number(decBtn.dataset.dec);
    const line = getCartLines().find((l) => l.product.id === id);
    if (line) setCartQty(id, line.qty - 1); // qty 0 → setCartQty elimina la línea
  } else if (remBtn) {
    removeFromCart(Number(remBtn.dataset.rem));
    showToast('Producto eliminado.', { variant: 'success' });
  } else {
    return; // clic en otro lado de la lista: no hacemos nada
  }
  render();
});

/* ── Checkout simulado ───────────────────────────────────────────────── */

document.getElementById('checkout-btn')?.addEventListener('click', async (e) => {
  const button = e.currentTarget;
  // Evita iniciar otra operación si ya está deshabilitado.
  if (button.disabled) return;
  // El estado evita pagos duplicados y permite pintar el indicador antes del trabajo síncrono.
  button.disabled = true;
  button.classList.add('button--loading');
  button.setAttribute('aria-busy', 'true');
  try {
    await new Promise((resolve) => setTimeout(resolve, 0));
    const result = await placeOrderFromCart(getUser());
    if (result?.error?.code === 'OUT_OF_STOCK') {
      const { productId, available } = result.error;
      const product = findProduct(productId);
      showToast(`${product?.name || 'Producto'}: stock disponible ${available}.`);
      render();
    } else if (result?.error) {
      showToast(result.error.message);
    } else if (result?.order) {
      showOrderConfirmation(result.order, getUser());
      return;
    }
  } finally {
    button.disabled = false;
    button.classList.remove('button--loading');
    button.setAttribute('aria-busy', 'false');
  }
});

/**
 * Muestra la confirmación del pedido con su número, en lugar del carrito.
 * Se queda en esta página tanto para invitados como para usuarios logueados; el número siempre es visible.
 * @param {{id:string, total:number}} order - Pedido devuelto por la API.
 * @param {{isAuthenticated:boolean}} user - Usuario actual.
 */
function showOrderConfirmation(order, user) {
  bannerEl.innerHTML = '';
  summaryCard.hidden = true;
  const accountLink = user.isAuthenticated
    ? html`<a href="../mi-cuenta/mi-cuenta.html" class="button button--primary">Ver mis pedidos</a>`
    : html`<a href="../../../index.html" class="button button--primary">Seguir comprando</a>`;
  listEl.innerHTML = html`<article class="card empty-state order-confirm" role="status">
    <h2>¡Pedido confirmado!</h2>
    <p class="u-text-secondary">Tu número de pedido es</p>
    <p class="order-confirm__number" id="order-confirm-id">${order.id}</p>
    <p class="u-text-sm">Total: ${formatARS(order.total)}</p>
    ${accountLink}
  </article>`;
}

/**
 * Carga el catálogo desde la API (los precios y el stock del carrito salen de ahí) y dibuja el carrito.
 */
async function init() {
  // Aviso dejado por "Repetir pedido" (mi-cuenta) antes de redirigir aquí.
  const flash = sessionStorage.getItem('cm_flash');
  if (flash) {
    sessionStorage.removeItem('cm_flash');
    showToast(flash);
  }
  try {
    await refreshProducts();
  } catch (err) {
    showToast(err.message);
  }
  render();
}

init();
