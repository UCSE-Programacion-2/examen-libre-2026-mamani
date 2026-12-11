/**
 * sales.js — indicadores del backoffice de ventas contra la API (solo admin).
 *
 * La API calcula sobre TODOS los pedidos, sin importar los filtros de la pantalla.
 * La forma de la respuesta coincide con computeKpis() y computeBestsellers() de admin-ventas/sales-logic.js.
 */

import { request } from './http-client.js';

/** Cantidad de productos del ranking que pide la pantalla (igual que el default de la API). */
const DEFAULT_BESTSELLERS = 4;

/**
 * Resumen de ventas (GET /api/admin/sales/summary).
 * @param {number} [limitBestsellers=4] - Cuántos productos devolver en el ranking "Más vendidos".
 * @returns {Promise<{totalVentas:number, cantidadPedidos:number, pendientes:number, conCombo:number, ticketPromedio:number, bestsellers:Array<{productId:number, name:string, qty:number}>}>}
 */
export async function getSalesSummary(limitBestsellers = DEFAULT_BESTSELLERS) {
  return request('GET', `/api/admin/sales/summary?limitBestsellers=${Number(limitBestsellers)}`);
}
