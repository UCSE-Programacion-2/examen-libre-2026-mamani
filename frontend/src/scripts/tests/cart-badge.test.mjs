/**
 * El contador del carrito cuenta unidades desde localStorage, sin depender del caché de productos,
 * y se actualiza cuando cambia el carrito (agregar desde otra página o confirmar un pedido).
 */
import { test, beforeEach } from 'node:test';
import assert from 'node:assert/strict';

const store = new Map();
globalThis.localStorage = {
  getItem: (key) => (store.has(key) ? store.get(key) : null),
  setItem: (key, value) => store.set(key, String(value)),
  removeItem: (key) => store.delete(key),
};

// DOM mínimo: un único contador y un window que emite eventos.
const counter = { textContent: '' };
globalThis.document = { getElementById: (id) => (id === 'navbar-cart-count' ? counter : null) };
globalThis.window = new EventTarget();

const { KEYS, writeJson } = await import('../../api/json-store.js');
const { saveCart } = await import('../../api/cart.js');
const { updateCartBadge } = await import('../../components/cart-badge.js');

beforeEach(() => {
  store.clear();
  counter.textContent = '';
});

test('el contador suma unidades aunque el catálogo no esté cargado en esta página', () => {
  writeJson(KEYS.CART, [
    { productId: 1, qty: 2 },
    { productId: 7, qty: 3 },
  ]);
  updateCartBadge();
  assert.equal(counter.textContent, '5');
});

test('guardar el carrito actualiza el contador sin recargar la página', () => {
  writeJson(KEYS.CART, [{ productId: 1, qty: 2 }]);
  updateCartBadge();
  assert.equal(counter.textContent, '2');

  saveCart([{ productId: 1, qty: 4 }]);
  assert.equal(counter.textContent, '4');

  saveCart([]);
  assert.equal(counter.textContent, '0');
});
