/**
 * orders.js — pedidos contra la API: confirmar el carrito, historial y gestión de estados (admin).
 *
 * La API valida stock y calcula precios y descuento. El frontend solo manda productId y cantidad.
 * Los invitados no tienen cuenta: la API exige nombre y correo, y el frontend usa datos genéricos (limitación conocida).
 */

import { request, ApiError } from './http-client.js';
import { refreshCurrentUser, getUser } from './session.js';
import { getCart, saveCart } from './cart.js';
import { findProduct } from './products.js';
import { ORDER_STATUS_CODE, ORDER_STATUS_LABEL } from './data.js';

/** Datos que se envían cuando el comprador no tiene cuenta (la API los exige para pedidos anónimos). */
const GUEST_CUSTOMER = { customerName: 'Cliente Invitado', customerEmail: 'invitado@jujuy.com' };

const SESSION_EXPIRED_MESSAGE =
  'Tu sesión venció. Iniciá sesión de nuevo para confirmar el pedido.';

/**
 * Renueva la sesión antes de confirmar un pedido de usuario logueado. Tras recargar, el access token ya no está en memoria.
 * @returns {Promise<{error:{code:string, message:string}}|null>} null si sigue logueado; error si no, sin comprar como invitado.
 */
async function confirmSessionForOrder() {
  try {
    await refreshCurrentUser();
  } catch (err) {
    // Si la sesión local sigue, el fallo es de red u otro: se informa sin comprar.
    if (getUser().isAuthenticated)
      return { error: { code: err.code ?? 'SESSION_UNCONFIRMED', message: err.message } };
  }
  return getUser().isAuthenticated
    ? null
    : { error: { code: 'SESSION_EXPIRED', message: SESSION_EXPIRED_MESSAGE } };
}

/**
 * Convierte un pedido de la API al formato de la interfaz (estado con etiqueta, fecha legible).
 * @param {Object} o - OrderResponse de la API.
 * @returns {Object}
 */
export function toUi(o) {
  const created = new Date(o.createdAtUtc);
  return {
    id: o.id,
    customer: o.customer,
    email: o.email,
    items: o.items.map((i) => ({
      productId: i.productId,
      name: i.name,
      qty: i.qty,
      price: i.price,
    })),
    subtotal: o.subtotal,
    savings: o.savings,
    total: o.total,
    hasCombo: o.hasCombo,
    status: ORDER_STATUS_LABEL[o.status] ?? o.status,
    createdAtUtc: o.createdAtUtc,
    date: created.toLocaleString('es-AR'),
    shortDate: created.toLocaleTimeString('es-AR', { hour: '2-digit', minute: '2-digit' }),
  };
}

/**
 * Confirma el carrito en la API y, si sale bien, vacía el carrito local.
 * Si el usuario está logueado, primero renueva la sesión: sin renovar no se compra como invitado.
 * @param {{isAuthenticated:boolean, name:string, email:string}} user
 * @returns {Promise<{order:Object}|{error:{code:string, message:string, productId?:number, available?:number}}|null>}
 *          null si el carrito está vacío.
 */
export async function placeOrderFromCart(user) {
  const cart = getCart();
  if (cart.length === 0) return null;

  if (user.isAuthenticated) {
    const sessionError = await confirmSessionForOrder();
    if (sessionError) return sessionError;
  }

  const body = { items: cart.map((line) => ({ productId: line.productId, quantity: line.qty })) };
  if (!user.isAuthenticated) Object.assign(body, GUEST_CUSTOMER);

  try {
    const order = await request('POST', '/api/orders', { body });
    saveCart([]);
    return { order: toUi(order) };
  } catch (err) {
    if (!(err instanceof ApiError)) throw err;
    if (err.code === 'OUT_OF_STOCK') {
      const name = findProduct(err.details.productId)?.name ?? `Producto ${err.details.productId}`;
      return {
        error: {
          code: err.code,
          productId: err.details.productId,
          available: err.details.available,
          message: `${name}: stock disponible ${err.details.available}.`,
        },
      };
    }
    return { error: { code: err.code, message: err.message } };
  }
}

/**
 * Pedido por id (GET /api/orders/{id}). La API solo lo devuelve si es del usuario (o si es admin).
 * Lanza ApiError NOT_FOUND si no existe o no corresponde.
 * @param {string} orderId - Ej.: "CM-2049".
 * @returns {Promise<Object>} Pedido en formato de interfaz.
 */
export async function getOrder(orderId) {
  return toUi(await request('GET', `/api/orders/${encodeURIComponent(orderId)}`));
}

/**
 * Pedidos del usuario autenticado, del más nuevo al más viejo (primera página de hasta 100).
 * @returns {Promise<Object[]>}
 */
export async function getOrders() {
  const data = await request('GET', '/api/orders?pageSize=100');
  return data.items.map(toUi);
}

/**
 * Todos los pedidos para el backoffice (admin). Carga todas las páginas.
 * @param {{query?:string, status?:string, type?:string}} [filters] - status es una etiqueta de la interfaz o "Todos".
 * @returns {Promise<Object[]>}
 */
export async function getAllOrders(filters = {}) {
  const status =
    filters.status && filters.status !== 'Todos' ? (ORDER_STATUS_CODE[filters.status] ?? '') : '';
  const items = [];
  let page = 1;
  let totalPages;
  do {
    const params = new URLSearchParams({ page: String(page), pageSize: '100' });
    if (filters.query) params.set('query', filters.query);
    if (status) params.set('status', status);
    if (filters.type && filters.type !== 'Todos') params.set('type', filters.type);
    const data = await request('GET', `/api/admin/orders?${params}`);
    items.push(...data.items);
    totalPages = data.totalPages;
    page += 1;
  } while (page <= totalPages);
  return items.map(toUi);
}

/**
 * Cambia el estado de un pedido (admin). Recibe la etiqueta de la interfaz y la traduce al código de la API.
 * Lanza ApiError si la transición no está permitida (por ejemplo, salir de Cancelado).
 * @param {string} orderId - Ej.: "CM-2049".
 * @param {string} statusLabel - Una de ORDER_STATUSES.
 * @returns {Promise<Object>} Pedido actualizado.
 */
export async function updateOrderStatus(orderId, statusLabel) {
  const code = ORDER_STATUS_CODE[statusLabel];
  if (!code)
    throw new ApiError({
      status: 0,
      code: 'INVALID_STATUS',
      message: 'Estado de pedido no válido.',
    });
  return toUi(
    await request('PATCH', `/api/admin/orders/${encodeURIComponent(orderId)}/status`, {
      body: { status: code },
    }),
  );
}
