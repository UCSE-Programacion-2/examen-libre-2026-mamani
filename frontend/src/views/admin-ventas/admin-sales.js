/**
 * admin-sales.js — BACKOFFICE DE VENTAS Y CLIENTES (pages/admin-ventas.html).
 *
 * Responsabilidades (sólo admin):
 *   1. Calcular los indicadores (KPIs) a partir de los pedidos reales.
 *   2. Calcular el ranking de "Más vendidos".
 *   3. Listar pedidos con búsqueda y filtros (cliente/N° de pedido, estado, tipo de compra).
 *   4. Cambiar el estado de un pedido (Listo → En preparación → Retirado).
 *
 * Los KPIs y el ranking salen de GET /api/admin/sales/summary. Si ese pedido falla, se calculan desde los pedidos.
 */

import { getAllOrders, updateOrderStatus } from '../../api/orders.js';
import { getSalesSummary } from '../../api/sales.js';
import { findProduct, refreshProducts } from '../../api/products.js';
import { formatARS } from '../../utils/utils.js';
import {
  computeKpis,
  computeBestsellers,
  filterOrders,
  allowedNextStatuses,
} from './sales-logic.js';
import { html, raw } from '../../utils/html.js';
import { badge } from '../../components/badge.js';
import { renderDataList } from '../../components/data-list.js';
import { animateCounter } from '../../utils/animations.js';
import { ORDER_STATUSES, RUBRO_LABELS } from '../../api/data.js';
import { initLayout } from '../../components/layout.js';
import { requireAdmin } from '../../api/access.js';
import { showToast } from '../../components/toast.js';

/**
 * Inicializa la página. Sólo se ejecuta si el usuario es admin.
 */
function initSalesPage() {
  initLayout({ activePage: 'admin-ventas', isSubpage: true });

  /* ── Referencias al DOM ─────────────────────────────────────────────── */
  const tbody = document.getElementById('sales-table-body'); // filas de escritorio
  const cardList = document.getElementById('sales-card-list'); // tarjetas de móvil
  const countBadge = document.getElementById('sales-count-badge'); // "N pedidos"
  const searchInput = document.getElementById('sales-search');
  const statusSelect = document.getElementById('sales-status');
  const typeSelect = document.getElementById('sales-type');

  statusSelect.innerHTML = html`<option value="Todos">Todos</option>
    ${ORDER_STATUSES.map((status) => html`<option value="${status}">${status}</option>`)}`;

  /* ── Cálculo de indicadores (KPIs) ──────────────────────────────────── */

  /**
   * Escribe los KPIs en la pantalla. Los ids vienen de admin-ventas.html.
   * @param {ReturnType<typeof computeKpis>} k - Indicadores calculados.
   */
  let kpisAnimated = false;

  function renderKpis(k) {
    // Calcula el porcentaje de combos; usa cero si no hay pedidos para evitar dividir por cero.
    const pctCombo = k.cantidadPedidos ? Math.round((k.conCombo / k.cantidadPedidos) * 100) : 0;

    const showNumber = (id, value, format) => {
      const el = document.getElementById(id);
      // Tras la primera animación actualiza directamente para no repetirla.
      if (kpisAnimated) el.textContent = format(value);
      else animateCounter(el, value, format);
    };
    const setText = (id, text) => {
      document.getElementById(id).textContent = text;
    };

    showNumber('kpi-sales-total', k.totalVentas, formatARS);
    setText('kpi-sales-sub', `${k.cantidadPedidos} pedidos registrados`);
    showNumber('kpi-orders-count', k.cantidadPedidos, (v) => String(Math.round(v)));
    setText(
      'kpi-orders-sub',
      `${k.pendientes} ${k.pendientes === 1 ? 'listo' : 'listos'} para retirar`,
    );
    showNumber('kpi-combo-share', pctCombo, (v) => `${Math.round(v)}%`);
    setText('kpi-combo-sub', `${k.conCombo} pedidos con 10% OFF`);
    showNumber('kpi-ticket-avg', k.ticketPromedio, formatARS);
    setText('kpi-ticket-sub', 'Promedio por pedido');

    // Recuerda la primera animación para no repetirla en cada filtro.
    kpisAnimated = true;
  }

  /* ── Ranking de más vendidos ────────────────────────────────────────── */

  /**
   * Dibuja la lista de "Más vendidos" con el rubro de cada producto.
   * @param {Array<{productId:number, name:string, qty:number}>} top - Ranking ya calculado.
   */
  function renderBestsellers(top) {
    const list = document.getElementById('bestsellers-list');
    if (!list) return;

    if (top.length === 0) {
      list.innerHTML =
        '<li class="u-text-secondary u-text-sm">Todavía no hay ventas registradas.</li>';
      // Evita generar una lista de productos vacía.
      return;
    }

    list.innerHTML = top
      .map((item) => {
        const product = findProduct(item.productId);
        const rubro = product ? RUBRO_LABELS[product.rubro] || product.rubro : '';
        return html` <li class="bestsellers-list__item">
          <div>
            <p class="bestsellers-list__name">${item.name}</p>
            <p class="bestsellers-list__sub">${rubro}</p>
          </div>
          <span class="badge badge--accent">${item.qty} u.</span>
        </li>`;
      })
      .join('');
  }

  /* ── Filtros y listado ──────────────────────────────────────────────── */

  /** Fila de escritorio de un pedido. El combo se marca solo si corresponde. */
  function salesRowTemplate(o) {
    return html` <tr>
      <td>
        <strong>#${o.id}</strong><br /><span class="u-text-secondary u-text-sm"
          >${o.shortDate}</span
        >
      </td>
      <td>
        <strong>${o.customer}</strong><br /><span class="u-text-secondary u-text-sm"
          >${o.email}</span
        >
      </td>
      <td>
        ${itemsSummary(o)}
        ${
          o.hasCombo
            ? html`<div class="sales-combo-badge">${badge('accent', 'Combo -10%')}</div>`
            : ''
        }
      </td>
      <td><strong>${formatARS(o.total)}</strong></td>
      <td>${statusSelectTemplate(o)}</td>
    </tr>`;
  }

  /** Tarjeta de móvil de un pedido. */
  function salesCardTemplate(o) {
    return html` <div class="data-mobile-card">
      <div class="data-mobile-card__row">
        <strong>#${o.id} · ${o.shortDate}</strong><strong>${formatARS(o.total)}</strong>
      </div>
      <p>
        <strong>${o.customer}</strong> · <span class="u-text-secondary u-text-sm">${o.email}</span>
      </p>
      <p class="u-text-sm">${itemsSummary(o)}</p>
      ${o.hasCombo ? html`<div>${badge('accent', 'Combo -10%')}</div>` : ''}
      ${statusSelectTemplate(o)}
    </div>`;
  }

  /** Lee los filtros del DOM y devuelve los pedidos que cumplen. */
  function applyFilters(orders) {
    return filterOrders(orders, {
      query: searchInput.value,
      status: statusSelect.value,
      type: typeSelect.value,
    });
  }

  /**
   * Genera el <select> de estado de un pedido con el estado actual marcado.
   * @param {Object} order - Pedido.
   * @returns {string} HTML del select.
   */
  function statusSelectTemplate(order) {
    const nextStatuses = allowedNextStatuses(order.status);
    const options = [order.status, ...nextStatuses].map(
      (s) => html`<option value="${s}" ${s === order.status ? 'selected' : ''}>${s}</option>`,
    );
    return html`<select
      class="form-field__select"
      data-order-id="${order.id}"
      aria-label="Estado del pedido ${order.id}"
      ${nextStatuses.length === 0 ? 'disabled' : ''}
    >
      ${options}
    </select>`;
  }

  /**
   * Texto resumido de las líneas de un pedido: "1× Milanesa + 2× Papas".
   * @param {Object} order - Pedido.
   * @returns {string} Texto escapado.
   */
  function itemsSummary(order) {
    return raw(order.items.map((i) => html`${Number(i.qty)}× ${i.name}`).join(' + '));
  }

  /** Pedidos cargados desde la API. Los filtros de la página se aplican sobre este arreglo. */
  let orders = [];
  /** Resumen de GET /api/admin/sales/summary. Null si todavía no cargó o falló. */
  let summary = null;

  /**
   * Trae los indicadores desde la API. Si falla, queda en null y render() los calcula desde los pedidos.
   */
  async function loadSummary() {
    try {
      summary = await getSalesSummary();
    } catch (err) {
      summary = null;
      showToast(err.message);
    }
  }

  /**
   * Redibuja KPIs, ranking, contador, tabla y tarjetas según el estado actual.
   */
  function render() {
    renderKpis(summary ?? computeKpis(orders));
    renderBestsellers(summary?.bestsellers ?? computeBestsellers(orders));

    const filtered = applyFilters(orders);
    countBadge.textContent = `${filtered.length} pedidos`;

    renderDataList({
      tbody,
      cardList,
      items: filtered,
      row: salesRowTemplate,
      card: salesCardTemplate,
    });
  }

  /* ── Eventos ────────────────────────────────────────────────────────── */

  [searchInput, statusSelect, typeSelect].forEach((el) => el.addEventListener('input', render));

  /**
   * Cambio de estado: un solo handler para la tabla y las tarjetas.
   * Guarda el nuevo estado y muestra una confirmación.
   *
   * @param {Event} e - Evento "change" disparado por un <select data-order-id>.
   */
  async function onStatusChange(e) {
    const sel = e.target.closest('[data-order-id]');
    if (!sel) return;
    try {
      const target = await updateOrderStatus(sel.dataset.orderId, sel.value);
      orders = orders.map((o) => (o.id === target.id ? target : o));
      showToast(`Pedido #${target.id} actualizado a "${target.status}".`);
    } catch (err) {
      // Si la API rechaza el cambio, se vuelve a dibujar con el estado real.
      showToast(err.message);
    }
    await loadSummary(); // "pendientes" cambia al actualizar un estado
    render();
  }
  tbody.addEventListener('change', onStatusChange);
  cardList.addEventListener('change', onStatusChange);

  /** Carga los pedidos de todos los clientes desde la API y dibuja la página. */
  async function loadOrders() {
    try {
      await refreshProducts();
      orders = await getAllOrders();
    } catch (err) {
      showToast(err.message);
    }
    await loadSummary();
    render();
  }

  loadOrders();
}

if (requireAdmin(true)) {
  initSalesPage();
}
