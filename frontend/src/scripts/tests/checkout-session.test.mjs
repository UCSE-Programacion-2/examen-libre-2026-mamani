/**
 * Confirmar el carrito con sesión iniciada después de recargar la página (sin access token en memoria).
 * Usa un fetch falso que imita al backend: POST /api/orders sin Bearer y sin datos de invitado responde 422.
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

const { setFetchForTests } = await import('../../api/http-client.js');
const { KEYS } = await import('../../api/json-store.js');
const { refreshProducts } = await import('../../api/products.js');
const { addToCart, getCart } = await import('../../api/cart.js');
const { placeOrderFromCart } = await import('../../api/orders.js');
const { getUser } = await import('../../api/session.js');
const { clearSession } = await import('../../api/session-store.js');

const CLIENTE = { id: 'u-1', name: 'Ana Vieyra', email: 'ana@jujuy.com', role: 'client' };

/** Respuesta mínima compatible con fetch. */
function reply(status, body) {
  return {
    ok: status >= 200 && status < 300,
    status,
    text: async () => (body === undefined ? '' : JSON.stringify(body)),
  };
}

/** Producto con la forma que devuelve la API. */
function apiProduct(id) {
  return {
    id,
    name: `Producto ${id}`,
    price: 1000,
    category: 'minutas-rotiseria',
    rubro: 'rotiseria',
    description: '',
    imageUrl: '',
    caloriasAprox: 0,
    proteinasGramos: 0,
    porcionOTipo: 'Individual',
    stock: 5,
  };
}

/** Simula recargar la página: queda el usuario en localStorage, el access token en memoria se pierde. */
function reloadWithUserOnly() {
  clearSession(); // el token en memoria del módulo también se pierde al recargar
  store.set(KEYS.SESSION, JSON.stringify({ user: CLIENTE }));
}

/**
 * Backend falso. refreshOk controla si la cookie de refresh sigue valida.
 * Registra cada llamada para verificar qué se envió.
 */
function fakeBackend({ refreshOk }) {
  const calls = [];
  setFetchForTests(async (url, init = {}) => {
    const path = new URL(url).pathname;
    const auth = init.headers?.Authorization ?? null;
    const body = init.body ? JSON.parse(init.body) : undefined;
    calls.push({ method: init.method, path, auth, body });
    if (path === '/api/products')
      return reply(200, {
        items: [apiProduct(1)],
        page: 1,
        pageSize: 100,
        totalCount: 1,
        totalPages: 1,
      });
    if (path === '/api/auth/me')
      return auth === 'Bearer access-nuevo'
        ? reply(200, CLIENTE)
        : reply(401, { code: 'HTTP_401' });
    if (path === '/api/auth/refresh') {
      return refreshOk
        ? reply(200, {
            user: CLIENTE,
            accessToken: 'access-nuevo',
            accessTokenExpiresAtUtc: '2026-12-11T01:00:00Z',
          })
        : reply(401, { code: 'INVALID_REFRESH_TOKEN', detail: 'La sesión venció.' });
    }
    if (path === '/api/orders') {
      // Mismo comportamiento que el backend real: sin token, un pedido sin datos de invitado es 422.
      if (auth === 'Bearer access-nuevo')
        return reply(201, {
          id: 'CM-3001',
          customer: CLIENTE.name,
          email: CLIENTE.email,
          items: [],
          subtotal: 1000,
          savings: 0,
          total: 1000,
          hasCombo: false,
          status: 'PREPARING',
          createdAtUtc: '2026-12-11T00:00:00Z',
        });
      if (!body.customerName)
        return reply(422, { code: 'VALIDATION_ERROR', detail: 'El nombre es obligatorio.' });
      return reply(201, {
        id: 'CM-3002',
        customer: body.customerName,
        email: body.customerEmail,
        items: [],
        subtotal: 1000,
        savings: 0,
        total: 1000,
        hasCombo: false,
        status: 'PREPARING',
        createdAtUtc: '2026-12-11T00:00:00Z',
      });
    }
    throw new Error(`ruta inesperada ${init.method} ${path}`);
  });
  return calls;
}

beforeEach(() => {
  store.clear();
  setFetchForTests(null);
});

test('confirmar tras recargar renueva la sesión y el pedido sale autenticado', async () => {
  const calls = fakeBackend({ refreshOk: true });
  await refreshProducts();
  addToCart(1, 1);
  reloadWithUserOnly();

  const result = await placeOrderFromCart(getUser());

  assert.equal(result.order?.id, 'CM-3001', `respuesta inesperada: ${JSON.stringify(result)}`);
  const orderCall = calls.find((c) => c.path === '/api/orders');
  assert.equal(orderCall.auth, 'Bearer access-nuevo');
  assert.equal(
    orderCall.body.customerName,
    undefined,
    'un cliente logueado no envía datos de invitado',
  );
  assert.deepEqual(getCart(), []);
});

test('si la sesión no se puede renovar, no compra como invitado y conserva el carrito', async () => {
  const calls = fakeBackend({ refreshOk: false });
  await refreshProducts();
  addToCart(1, 1);
  reloadWithUserOnly();

  const result = await placeOrderFromCart(getUser());

  assert.equal(result.error?.code, 'SESSION_EXPIRED');
  assert.match(result.error.message, /iniciá sesión/i);
  assert.equal(
    calls.some((c) => c.path === '/api/orders'),
    false,
    'no debe llegar a POST /api/orders',
  );
  assert.equal(getCart().length, 1);
});
