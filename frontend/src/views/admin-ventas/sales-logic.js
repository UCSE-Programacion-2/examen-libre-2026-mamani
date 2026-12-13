/**
 * sales-logic.js: CALCULOS PUROS del backoffice de ventas.
 *
 * No toca el DOM ni localStorage: recibe pedidos y devuelve resultados.
 * Por eso se prueba con node --test (scripts/tests/admin-logic.test.mjs).
 */

import { ORDER_STATUS } from '../../api/data.js';

/** Indica si el pedido cuenta para las ventas del mes UTC actual. */
export function isInSalesScope(order, now = new Date()) {
  const created = new Date(order.createdAtUtc);
  return (
    order.status !== ORDER_STATUS.CANCELLED &&
    created.getUTCFullYear() === now.getUTCFullYear() &&
    created.getUTCMonth() === now.getUTCMonth()
  );
}

/** Devuelve las transiciones disponibles desde el estado actual. */
export function allowedNextStatuses(status) {
  if (status === ORDER_STATUS.PREPARING) return [ORDER_STATUS.READY, ORDER_STATUS.CANCELLED];
  if (status === ORDER_STATUS.READY) return [ORDER_STATUS.PICKED_UP, ORDER_STATUS.CANCELLED];
  return [];
}

/**
 * Indicadores del mes UTC sobre los pedidos en alcance (no sobre el filtro).
 * @param {Array<Object>} orders - Pedidos.
 * @returns {{totalVentas:number, cantidadPedidos:number, pendientes:number, conCombo:number, ticketPromedio:number}}
 */
export function computeKpis(orders, now = new Date()) {
  const scopedOrders = orders.filter((order) => isInSalesScope(order, now));
  const cantidadPedidos = scopedOrders.length;
  const totalVentas = scopedOrders.reduce((sum, o) => sum + o.total, 0);
  const pendientes = scopedOrders.filter((o) => o.status === ORDER_STATUS.READY).length;
  const conCombo = scopedOrders.filter((o) => o.hasCombo).length;
  // Evitamos dividir por cero cuando todavía no hay pedidos.
  const ticketPromedio = cantidadPedidos ? Math.round(totalVentas / cantidadPedidos) : 0;
  return { totalVentas, cantidadPedidos, pendientes, conCombo, ticketPromedio };
}

/**
 * Ranking de productos por unidades vendidas.
 * @param {Array<Object>} orders - Pedidos con items {productId, name, qty}.
 * @param {number} [limit=4] - Cuántos productos devolver.
 * @returns {Array<{productId:number, name:string, qty:number}>}
 */
export function computeBestsellers(orders, limit = 4, now = new Date()) {
  const totals = new Map();
  for (const order of orders) {
    if (!isInSalesScope(order, now)) continue;
    for (const item of order.items) {
      const current = totals.get(item.productId) || {
        productId: item.productId,
        name: item.name,
        qty: 0,
      };
      current.qty += item.qty;
      totals.set(item.productId, current);
    }
  }
  return [...totals.values()].sort((a, b) => b.qty - a.qty).slice(0, limit);
}

/**
 * Filtra pedidos por texto, estado y tipo de compra.
 * @param {Array<Object>} orders - Pedidos.
 * @param {{query:string, status:string, type:string}} filters - "Todos" desactiva estado o tipo.
 * @returns {Array<Object>} Pedidos que cumplen todos los filtros.
 */
export function filterOrders(orders, { query, status, type }) {
  const q = query.trim().toLowerCase();
  return orders.filter((o) => {
    if (q && !o.customer.toLowerCase().includes(q) && !o.id.toLowerCase().includes(q)) return false;
    if (status !== 'Todos' && o.status !== status) return false;
    if (type === 'Combo' && !o.hasCombo) return false;
    if (type === 'Simple' && o.hasCombo) return false;
    return true;
  });
}
