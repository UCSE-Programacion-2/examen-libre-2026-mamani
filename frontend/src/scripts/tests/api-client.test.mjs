/**
 * Pruebas de la capa API del frontend con un fetch falso: no requieren el backend corriendo.
 * Cubren el cliente HTTP (errores, refresh de token), el caché del catálogo, el carrito con combo y el checkout.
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

const { setFetchForTests, request, ApiError } = await import('../../api/http-client.js');
const { saveSession, getAccessToken } = await import('../../api/session-store.js');
const { refreshProducts, findProduct } = await import('../../api/products.js');
const { addToCart, getCart, getCartSummary } = await import('../../api/cart.js');
const { placeOrderFromCart } = await import('../../api/orders.js');
const { loginUser } = await import('../../api/accounts.js');
const { getUser, logoutUser } = await import('../../api/session.js');

/** Respuesta mínima compatible con fetch. */
function reply(status, body) {
  return {
    ok: status >= 200 && status < 300,
    status,
    text: async () => (body === undefined ? '' : JSON.stringify(body)),
  };
}

/** Producto con la forma que devuelve la API. */
function apiProduct(id, overrides = {}) {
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
    ...overrides,
  };
}

/** Página de catálogo con un solo item de respuesta. */
function catalogPage(items) {
  return reply(200, { items, page: 1, pageSize: 100, totalCount: items.length, totalPages: 1 });
}

/** Instala un fetch falso que responde según la ruta. */
function fakeApi(handler) {
  setFetchForTests(async (url, init = {}) => handler(new URL(url), init));
}

beforeEach(() => {
  store.clear();
  setFetchForTests(null);
});

test('un error ProblemDetails se convierte en ApiError con code y mensaje en español', async () => {
  fakeApi(() =>
    reply(409, {
      title: 'Conflict',
      status: 409,
      detail: 'Esos productos ya no tienen stock disponible.',
      code: 'OUT_OF_STOCK',
      productId: 1,
      available: 0,
    }),
  );
  await assert.rejects(request('GET', '/api/x', { auth: false }), (err) => {
    assert.ok(err instanceof ApiError);
    assert.equal(err.code, 'OUT_OF_STOCK');
    assert.equal(err.status, 409);
    assert.equal(err.message, 'Esos productos ya no tienen stock disponible.');
    assert.equal(err.details.productId, 1);
    return true;
  });
});

test('una falla de red se informa como NETWORK_ERROR', async () => {
  fakeApi(() => {
    throw new TypeError('fetch failed');
  });
  await assert.rejects(request('GET', '/api/products', { auth: false }), { code: 'NETWORK_ERROR' });
});

test('ante 401 rota el refresh token una vez, reintenta y guarda la sesión nueva', async () => {
  saveSession({
    accessToken: 'viejo',
    refreshToken: 'r1',
    user: { id: 'u', name: 'Ana', email: 'ana@x.com', role: 'client' },
  });
  const seen = [];
  fakeApi((url, init) => {
    seen.push(url.pathname);
    if (url.pathname === '/api/auth/me' && init.headers.Authorization === 'Bearer viejo')
      return reply(401, { code: 'UNAUTHORIZED', detail: 'No autorizado' });
    if (url.pathname === '/api/auth/refresh')
      return reply(200, {
        user: { id: 'u', name: 'Ana', email: 'ana@x.com', role: 'client' },
        accessToken: 'nuevo',
        refreshToken: 'r2',
      });
    return reply(200, { id: 'u', name: 'Ana', email: 'ana@x.com', role: 'client' });
  });
  const me = await request('GET', '/api/auth/me');
  assert.equal(me.name, 'Ana');
  assert.deepEqual(seen, ['/api/auth/me', '/api/auth/refresh', '/api/auth/me']);
  assert.equal(getAccessToken(), 'nuevo', 'el access token renovado queda en memoria');
  assert.equal(
    store.get('cm_session_v3').includes('accessToken'),
    false,
    'el access token no se guarda en localStorage',
  );
  assert.equal(
    store.get('cm_session_v3').includes('refreshToken'),
    false,
    'el refresh token nunca se guarda en JS',
  );
});

test('el catálogo se carga desde la API, usa imageUrl como image y queda en caché', async () => {
  fakeApi((url) => {
    assert.equal(url.pathname, '/api/products');
    return catalogPage([apiProduct(1, { imageUrl: 'http://img/1.jpg' }), apiProduct(2)]);
  });
  await refreshProducts();
  assert.equal(findProduct(1).image, 'http://img/1.jpg');
  assert.equal(findProduct(2).image, 'assets/logo-curl-milanesa.png');
});

test('el carrito respeta el stock del caché y el combo redondea como el backend', async () => {
  fakeApi(() =>
    catalogPage([
      apiProduct(1, { price: 1005, rubro: 'rotiseria', stock: 9 }),
      apiProduct(2, { price: 0, rubro: 'gimnasio', stock: 9 }),
    ]),
  );
  await refreshProducts();
  assert.equal(addToCart(1, 20), true);
  assert.equal(getCart()[0].qty, 9);
  addToCart(2, 1);
  const summary = getCartSummary();
  assert.equal(summary.hasCombo, true);
  assert.equal(summary.subtotal, 1005 * 9);
  assert.equal(summary.discount, Math.round(1005 * 9 * 0.1));
});

test('confirmar con stock insuficiente devuelve el mensaje del frontend y conserva el carrito', async () => {
  fakeApi((url, init) => {
    if (url.pathname === '/api/products') return catalogPage([apiProduct(1, { name: 'Milanesa' })]);
    if (url.pathname === '/api/orders')
      return reply(409, {
        code: 'OUT_OF_STOCK',
        detail: 'Esos productos ya no tienen stock disponible.',
        productId: 1,
        available: 2,
      });
    throw new Error(`ruta inesperada ${init.method} ${url.pathname}`);
  });
  await refreshProducts();
  addToCart(1, 3);
  const result = await placeOrderFromCart({ isAuthenticated: false, name: '', email: '' });
  assert.equal(result.error.code, 'OUT_OF_STOCK');
  assert.equal(result.error.message, 'Milanesa: stock disponible 2.');
  assert.equal(getCart().length, 1);
});

test('confirmar un pedido válido devuelve el pedido con etiqueta de estado y vacía el carrito', async () => {
  let sent;
  fakeApi((url, init) => {
    if (url.pathname === '/api/products') return catalogPage([apiProduct(1)]);
    sent = JSON.parse(init.body);
    return reply(201, {
      id: 'CM-2049',
      customer: 'Cliente Invitado',
      email: 'invitado@jujuy.com',
      items: [{ productId: 1, name: 'Producto 1', qty: 1, price: 1000 }],
      subtotal: 1000,
      savings: 0,
      total: 1000,
      hasCombo: false,
      status: 'PREPARING',
      createdAtUtc: '2026-12-08T00:00:00Z',
      totalItems: 1,
    });
  });
  await refreshProducts();
  addToCart(1, 1);
  const result = await placeOrderFromCart({ isAuthenticated: false, name: '', email: '' });
  assert.equal(result.order.id, 'CM-2049');
  assert.equal(result.order.status, 'En preparación');
  assert.deepEqual(sent.items, [{ productId: 1, quantity: 1 }]);
  assert.equal(sent.customerEmail, 'invitado@jujuy.com');
  assert.deepEqual(getCart(), []);
});

test('un login incorrecto devuelve el mensaje de la API y un login correcto guarda la sesión', async () => {
  fakeApi((url, init) => {
    const body = JSON.parse(init.body);
    if (body.password === 'mal')
      return reply(401, {
        code: 'INVALID_CREDENTIALS',
        detail: 'Correo o contraseña incorrectos.',
      });
    return reply(200, {
      user: { id: 'u1', name: 'Lucía', email: body.email, role: 'admin' },
      accessToken: 'a',
      refreshToken: 'r',
      accessTokenExpiresAtUtc: '',
      refreshTokenExpiresAtUtc: '',
    });
  });
  const bad = await loginUser({ email: 'lucia@x.com', password: 'mal' });
  assert.deepEqual(bad, {
    error: { code: 'INVALID_CREDENTIALS', message: 'Correo o contraseña incorrectos.' },
  });
  const good = await loginUser({ email: 'lucia@x.com', password: 'bien-segura' });
  assert.equal(good.user.role, 'admin');
  assert.equal(getUser().role, 'admin');
  assert.equal(getUser().isAuthenticated, true);
});

test('cerrar sesión borra la sesión local aunque la API no responda', async () => {
  saveSession({
    accessToken: 'a',
    refreshToken: 'r',
    user: { id: 'u', name: 'Ana', email: 'ana@x.com', role: 'client' },
  });
  fakeApi(() => {
    throw new TypeError('sin red');
  });
  await logoutUser();
  assert.equal(getUser().isAuthenticated, false);
  assert.equal(getUser().role, 'guest');
});
