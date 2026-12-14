/**
 * account.js — LÓGICA DE "MI CUENTA" (pages/mi-cuenta.html).
 *
 * Responsabilidades:
 *   1. Mostrar nombre, email e inicial (avatar) del usuario.
 *   2. Dibujar el historial de pedidos con su estado y su total.
 *   3. "Repetir pedido": vuelve a poner esos productos en el carrito.
 *   4. "Cerrar sesión": borra la sesión y vuelve al login.
 * Sin sesión redirige al login: esta página ya no muestra un perfil de demo para invitados.
 */

import { getUser, logoutUser, refreshCurrentUser } from '../../api/session.js';
import { requireSession } from '../../api/access.js';
import { getOrders, getOrder } from '../../api/orders.js';
import { getActiveMembership } from '../../api/memberships.js';
import { statusBadge } from '../../components/badge.js';
import { addToCart } from '../../api/cart.js';
import { refreshProducts } from '../../api/products.js';
import { formatARS } from '../../utils/utils.js';
import { html } from '../../utils/html.js';
import { initLayout } from '../../components/layout.js';
import { showToast } from '../../components/toast.js';

// isSubpage:true porque esta página está dentro de /pages.
initLayout({ activePage: 'mi-cuenta', isSubpage: true });

/* ── Datos del usuario ───────────────────────────────────────────────── */

/**
 * Datos a mostrar. Solo se llama con sesión activa (requireSession).
 * @param {{name:string, email:string}} u - Usuario de session.js.
 * @returns {{name:string, email:string}}
 */
function profileFrom(u) {
  return { name: u.name, email: u.email };
}

/**
 * Inicial(es) del nombre para el avatar. "Lucía Aramayo" → "LA".
 * @param {string} name - Nombre completo.
 * @returns {string} Hasta dos letras en mayúscula.
 */
function initialsOf(name) {
  return name
    .split(' ')
    .filter(Boolean)
    .map((w) => w[0])
    .join('')
    .slice(0, 2)
    .toUpperCase();
}

/* ── Pintado de datos de perfil ──────────────────────────────────────── */

/**
 * Pinta nombre, email e inicial. textContent: sin riesgo de HTML.
 * @param {{name:string, email:string}} profile
 */
function paintProfile({ name, email }) {
  document.getElementById('account-name').textContent = name;
  document.getElementById('account-email').textContent = email;
  document.getElementById('account-avatar').textContent = initialsOf(name);
}

/* ── Historial de pedidos ────────────────────────────────────────────── */

/** Contenedor donde se dibujan las tarjetas de pedido. */
const ordersList = document.getElementById('account-orders-list');
/** Pedidos del usuario (del más nuevo al más viejo). Se cargan desde la API en init(). */
let orders = [];

/**
 * Dibuja una tarjeta de pedido: encabezado, líneas, ahorro y total.
 * @param {Object} order - Pedido con id, date, status, items, hasCombo, savings y total.
 * @returns {SafeHtml} Tarjeta ya escapada.
 */
function orderCardTemplate(order) {
  // html`` escapa id, fecha, estado y nombres de producto.
  return html` <article class="card order-card">
    <div class="order-card__header">
      <div>
        <h3 class="order-card__id">Pedido #${order.id}</h3>
        <p class="order-card__meta">${order.date}</p>
      </div>
      <div class="order-card__badges">
        ${
          order.hasCombo
            ? html`<span class="badge badge--accent">Combo Pump &amp; Mila (-10%)</span>`
            : ''
        }
        ${statusBadge(order.status)}
      </div>
    </div>

    <!-- Líneas del pedido: cantidad × nombre y subtotal de la línea -->
    <div class="order-card__items">
      ${order.items.map(
        (i) =>
          html` <div class="order-card__item-row">
            <span>${Number(i.qty)}× ${i.name}</span>
            <strong>${formatARS(i.price * i.qty)}</strong>
          </div>`,
      )}
    </div>

    <div class="order-card__footer">
      <div>
        ${
          order.hasCombo
            ? html`<p class="order-card__savings">Ahorro Combo: -${formatARS(order.savings)}</p>`
            : ''
        }
        <p class="order-card__total">Total: ${formatARS(order.total)}</p>
      </div>
      <button type="button" class="button button--outline button--sm" data-repeat="${order.id}">
        Repetir pedido
      </button>
    </div>
  </article>`;
}

/** Dibuja el historial; si está vacío muestra un mensaje en lugar de una lista vacía. */
function renderOrders() {
  ordersList.innerHTML = orders.length
    ? orders.map(orderCardTemplate).join('')
    : '<p class="account-orders__empty">Todavía no tenés pedidos.</p>';
}

/** Carga el catálogo (para "Repetir pedido") y el historial desde la API. */
async function init() {
  // Primero los datos locales (sin esperar red); después, los de GET /api/auth/me.
  paintProfile(profileFrom(getUser()));
  try {
    paintProfile(profileFrom((await refreshCurrentUser()) ?? getUser()));
  } catch {
    // Sin red: quedan los datos locales ya pintados.
  }
  try {
    const membership = await getActiveMembership();
    if (membership) {
      const card = document.getElementById('membership-card');
      const date = new Date(membership.endsAtUtc).toLocaleDateString('es-AR', {
        timeZone: 'UTC',
        day: '2-digit',
        month: '2-digit',
        year: 'numeric',
      });
      card.querySelector('.membership-card__title').textContent = membership.productName;
      card.querySelector('.membership-card__text').textContent =
        `Acceso sala de musculación · Vence el ${date}.`;
      card.querySelector('.membership-card__code').textContent =
        `Presentá tu DNI o código #${membership.id} en recepción.`;
      card.hidden = false;
    }
  } catch (err) {
    showToast(err.message);
  }
  try {
    await refreshProducts();
    orders = await getOrders();
  } catch (err) {
    showToast(err.message);
  }
  renderOrders();
}

if (requireSession(true)) init();

/**
 * "Repetir pedido": agrega al carrito cada producto del pedido original.
 * Consulta el pedido en GET /api/orders/{id} antes de repetirlo: el historial cargado puede estar viejo.
 * Si algún producto ya no tiene stock, avisa cuántos se pudieron agregar.
 */
ordersList.addEventListener('click', async (e) => {
  const btn = e.target.closest('[data-repeat]');
  if (!btn) return;

  let order;
  try {
    order = await getOrder(btn.dataset.repeat);
  } catch (err) {
    showToast(err.code === 'NOT_FOUND' ? 'Ese pedido ya no existe.' : err.message);
    return;
  }

  const results = order.items.map((i) => addToCart(i.productId, i.qty));
  const addedCount = results.filter(Boolean).length;

  if (addedCount === 0) {
    // El aviso temporal explica por qué no se repitió el pedido.
    showToast('Esos productos ya no tienen stock disponible.');
    return;
  }
  // Aviso parcial: se muestra en el carrito después de la redirección.
  if (addedCount < order.items.length) {
    sessionStorage.setItem(
      'cm_flash',
      `Se agregaron ${addedCount} de ${order.items.length} productos: el resto no tiene stock.`,
    );
  }
  // Lleva al carrito para confirmar: el pedido nuevo se crea recién al confirmar allí.
  window.location.href = '../carrito/carrito.html';
});

/* ── Cerrar sesión ───────────────────────────────────────────────────── */

document.getElementById('logout-btn')?.addEventListener('click', async () => {
  await logoutUser(); // revoca el token en la API y vuelve el usuario a invitado
  window.location.href = '../auth/auth.html';
});
