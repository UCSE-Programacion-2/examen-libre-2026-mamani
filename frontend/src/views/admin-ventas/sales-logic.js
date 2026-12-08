/**
 * sales-logic.js: CALCULOS PUROS del backoffice de ventas.
 *
 * No toca el DOM ni localStorage: recibe pedidos y devuelve resultados.
 * Por eso se prueba con node --test (scripts/tests/admin-logic.test.mjs).
 */

import { ORDER_STATUS } from '../../api/data.js';

/**
 * Indicadores generales sobre TODOS los pedidos (no sobre el filtro).
 * @param {Array<Object>} orders - Pedidos.
 * @returns {{totalVentas:number, cantidadPedidos:number, pendientes:number, conCombo:number, ticketPromedio:number}}
 */
export function computeKpis(orders) {
  const cantidadPedidos = orders.length;
  const totalVentas = orders.reduce((sum, o) => sum + o.total, 0);
  const pendientes = orders.filter((o) => o.status === ORDER_STATUS.READY).length;
  const conCombo = orders.filter((o) => o.hasCombo).length;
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
export function computeBestsellers(orders, limit = 4) {
  const totals = new Map();
  for (const order of orders) {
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
