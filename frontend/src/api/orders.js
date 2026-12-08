/**
 * orders.js — PEDIDOS: historial, compra desde el carrito y cambios de estado.
 *
 * Reglas de stock (la parte más delicada del sitio):
 *   - Comprar: se valida TODO el carrito antes de tocar nada. Si una línea no alcanza,
 *     no se crea pedido y el stock no cambia.
 *   - Cancelar: devuelve exactamente las unidades del pedido, una sola vez.
 *   - "Cancelado" es final: un pedido cancelado no vuelve a otro estado.
 *
 * Depende de products.js (stock), cart.js (líneas y totales) y json-store.js (guardado).
 */

import { KEYS, readListOrSeed, writeJson } from './json-store.js';
import { getProducts, saveProducts } from './products.js';
import { getCart, saveCart, getCartLines, getCartSummary } from './cart.js';
import { INITIAL_ORDERS, ORDER_STATUS } from './data.js';

/**
 * Historial de pedidos, del más nuevo al más viejo. Primera visita: INITIAL_ORDERS.
 * @returns {Array<Object>} Pedidos.
 */
export function getOrders() {
  return readListOrSeed(KEYS.ORDERS, INITIAL_ORDERS);
}

/**
 * Reemplaza el historial completo.
 * @param {Array<Object>} orders - Nueva lista.
 */
export function saveOrders(orders) {
  writeJson(KEYS.ORDERS, orders);
}

/**
 * Crea un pedido con el carrito actual y descuenta el stock.
 *
 * Pasos: 1) quitar líneas de productos borrados; 2) validar cantidades contra stock;
 * 3) descontar stock; 4) guardar pedido y vaciar carrito.
 *
 * @param {Object} user - Usuario de session.js (nombre y correo si está logueado).
 * @returns {{order:Object}|{error:{code:string, productId:number, available:number}}|null}
 *          null si el carrito está vacío; error si falta stock.
 */
export function placeOrderFromCart(user) {
  const products = getProducts();
  const cart = getCart().filter((entry) =>
    products.some((item) => item.id === Number(entry.productId)),
  );
  if (cart.length !== getCart().length) saveCart(cart);
  if (cart.length === 0) return null;

  const requested = new Map();
  for (const entry of cart) {
    const id = Number(entry.productId);
    requested.set(id, (requested.get(id) || 0) + entry.qty);
    const product = products.find((item) => item.id === id);
    const available = product ? product.stock : 0;
    if (!product || requested.get(id) > available) {
      return { error: { code: 'OUT_OF_STOCK', productId: id, available } };
    }
  }

  const lines = getCartLines();
  const summary = getCartSummary();
  const orders = getOrders();

  const lastNumber = Math.max(
    2048,
    ...orders.map((o) => Number(String(o.id).replace('CM-', '')) || 0),
  );

  const order = {
    id: `CM-${lastNumber + 1}`,
    date: 'Recién · Retiro en local',
    shortDate: 'Ahora',
    customer: user.isAuthenticated ? user.name : 'Cliente Invitado',
    email: user.isAuthenticated ? user.email : 'invitado@jujuy.com',
    items: lines.map((line) => ({
      productId: line.product.id,
      name: line.product.name,
      qty: line.qty,
      price: line.product.price,
    })),
    hasCombo: summary.hasCombo,
    savings: summary.discount,
    total: summary.total,
    status: ORDER_STATUS.PREPARING, // estado inicial de todo pedido nuevo
  };

  for (const product of products) product.stock -= requested.get(product.id) || 0;
  saveProducts(products);
  orders.unshift(order);
  saveOrders(orders);
  saveCart([]);
  return { order };
}

/**
 * Cambia el estado de un pedido. Al pasar a "Cancelado" devuelve el stock de cada línea.
 * Si el producto ya no existe, esa línea se ignora (no hay dónde devolverla).
 *
 * @param {string} orderId - Id del pedido, p. ej. "CM-2049".
 * @param {string} status - Nuevo estado.
 * @returns {Object|null} Pedido actualizado; null si no existe o la transición está prohibida.
 */
export function updateOrderStatus(orderId, status) {
  const orders = getOrders();
  const order = orders.find((item) => item.id === orderId);
  if (!order) return null;

  // Un pedido cancelado es final: impedir otra transición evita reponer stock dos veces.
  if (order.status === ORDER_STATUS.CANCELLED) {
    return status === ORDER_STATUS.CANCELLED ? order : null;
  }

  if (status === ORDER_STATUS.CANCELLED) {
    const products = getProducts();
    for (const item of order.items) {
      const product = products.find((entry) => entry.id === Number(item.productId));
      if (product) product.stock += item.qty;
    }
    saveProducts(products);
  }
  order.status = status;
  saveOrders(orders);
  return order;
}
