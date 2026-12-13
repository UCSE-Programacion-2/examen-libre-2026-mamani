/**
 * Pruebas de GET /api/orders/{id} desde la capa de pedidos, con un fetch falso (no requiere backend).
 */
import { test, beforeEach } from 'node:test';
import assert from 'node:assert/strict';

// localStorage mínimo para ejecutar los módulos fuera del navegador.
const store = new Map();
globalThis.localStorage = {
  getItem: (key) => (store.has(key) ? store.get(key) : null),
  setItem: (key, value) => store.set(key, String(value)),
  removeItem: (key) => store.delete(key),
};

const { setFetchForTests, ApiError } = await import('../../api/http-client.js');
const { saveSession } = await import('../../api/session-store.js');
const { getOrder } = await import('../../api/orders.js');

/** Respuesta mínima compatible con fetch. */
function reply(status, body) {
  return {
    ok: status >= 200 && status < 300,
    status,
    text: async () => (body === undefined ? '' : JSON.stringify(body)),
  };
}

/** Pedido con la forma que devuelve la API (OrderResponse). */
function apiOrder(overrides = {}) {
  return {
    id: 'CM-2049',
    customer: 'Ana Vieyra',
    email: 'ana@jujuy.com',
    items: [{ productId: 1, name: 'Milanesa Napolitana Proteica', qty: 2, price: 4500 }],
    subtotal: 9000,
    savings: 0,
    total: 9000,
    hasCombo: false,
    status: 'READY',
    createdAtUtc: '2026-12-08T15:30:00Z',
    totalItems: 2,
    ...overrides,
  };
}

beforeEach(() => {
  store.clear();
  setFetchForTests(null);
});

test('getOrder pide GET /api/orders/{id} con el Bearer y devuelve el pedido en formato de interfaz', async () => {
  saveSession({
    accessToken: 'access-1',
    refreshToken: 'refresh-1',
    user: { id: 'u-1', name: 'Ana', email: 'ana@jujuy.com', role: 'client' },
  });
  let seen;
  setFetchForTests(async (url, init) => {
    seen = { path: new URL(url).pathname, method: init.method, auth: init.headers.Authorization };
    return reply(200, apiOrder());
  });

  const order = await getOrder('CM-2049');

  assert.deepEqual(seen, { path: '/api/orders/CM-2049', method: 'GET', auth: 'Bearer access-1' });
  assert.equal(order.id, 'CM-2049');
  assert.equal(order.status, 'Listo para retirar');
  assert.equal(order.items[0].name, 'Milanesa Napolitana Proteica');
  assert.equal(order.total, 9000);
});

test('getOrder codifica el id en la URL', async () => {
  let path;
  setFetchForTests(async (url) => {
    path = new URL(url).pathname;
    return reply(200, apiOrder({ id: 'CM 1/2' }));
  });

  await getOrder('CM 1/2');

  assert.equal(path, '/api/orders/CM%201%2F2');
});

test('getOrder con un pedido inexistente lanza ApiError NOT_FOUND con el mensaje de la API', async () => {
  setFetchForTests(async () =>
    reply(404, { status: 404, code: 'NOT_FOUND', detail: "Order with id 'CM-9' was not found." }),
  );

  await assert.rejects(getOrder('CM-9'), (err) => {
    assert.ok(err instanceof ApiError);
    assert.equal(err.status, 404);
    assert.equal(err.code, 'NOT_FOUND');
    assert.equal(err.message, "Order with id 'CM-9' was not found.");
    return true;
  });
});
