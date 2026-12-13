/** Pruebas del catálogo de administración con fetch falso. */
import { test, beforeEach } from 'node:test';
import assert from 'node:assert/strict';
import { refreshAdminProducts, refreshProducts, findProduct } from '../../api/products.js';
import { setFetchForTests, ApiError } from '../../api/http-client.js';
import { saveSession } from '../../api/session-store.js';

// localStorage mínimo para ejecutar los módulos fuera del navegador.
const store = new Map();
globalThis.localStorage = {
  getItem: (key) => (store.has(key) ? store.get(key) : null),
  setItem: (key, value) => store.set(key, String(value)),
  removeItem: (key) => store.delete(key),
};

/** Respuesta mínima compatible con fetch. */
function reply(status, body) {
  return {
    ok: status >= 200 && status < 300,
    status,
    text: async () => (body === undefined ? '' : JSON.stringify(body)),
  };
}

beforeEach(() => {
  store.clear();
  setFetchForTests(null);
});

test('carga todas las páginas del catálogo admin con el token de la sesión', async () => {
  saveSession({
    accessToken: 'admin-token',
    refreshToken: 'r',
    user: { id: 'a-1', role: 'admin' },
  });
  const requests = [];
  setFetchForTests(async (url, init) => {
    const parsed = new URL(url);
    requests.push({
      path: parsed.pathname,
      page: parsed.searchParams.get('page'),
      pageSize: parsed.searchParams.get('pageSize'),
      method: init.method,
      auth: init.headers.Authorization,
    });
    const page = Number(parsed.searchParams.get('page'));
    return reply(200, {
      items: [{ id: page, imageUrl: page === 1 ? '/foto.png' : '' }],
      page,
      pageSize: 100,
      totalCount: 2,
      totalPages: 2,
    });
  });

  const products = await refreshAdminProducts();

  assert.deepEqual(
    requests,
    [1, 2].map((page) => ({
      path: '/api/admin/products',
      page: String(page),
      pageSize: '100',
      method: 'GET',
      auth: 'Bearer admin-token',
    })),
  );
  assert.deepEqual(products, [
    { id: 1, imageUrl: '/foto.png', image: '/foto.png' },
    { id: 2, imageUrl: '', image: 'assets/logo-curl-milanesa.png' },
  ]);
  assert.deepEqual(findProduct(1), products[0]);
  assert.deepEqual(findProduct(2), products[1]);
});

test('envía filtros con los nombres de la API y omite valores vacíos', async () => {
  let query;
  setFetchForTests(async (url) => {
    query = Object.fromEntries(new URL(url).searchParams);
    return reply(200, { items: [], totalPages: 1 });
  });

  await refreshAdminProducts({
    q: 'milanesa',
    rubro: 'rotiseria',
    sortBy: 'price',
    sortDirection: 'desc',
    categoria: '',
    minProteina: null,
    maxPrecio: undefined,
  });

  assert.deepEqual(query, {
    q: 'milanesa',
    rubro: 'rotiseria',
    sortBy: 'price',
    sortDirection: 'desc',
    page: '1',
    pageSize: '100',
  });
});

test('un 403 conserva código y estado de la API sin reemplazar el caché', async () => {
  setFetchForTests(async () => reply(200, { items: [{ id: 7 }], totalPages: 1 }));
  const [product] = await refreshAdminProducts();
  setFetchForTests(async () =>
    reply(403, { status: 403, code: 'FORBIDDEN', detail: 'Sin permiso.' }),
  );

  await assert.rejects(refreshAdminProducts(), (err) => {
    assert.ok(err instanceof ApiError);
    assert.equal(err.code, 'FORBIDDEN');
    assert.equal(err.status, 403);
    return true;
  });
  assert.deepEqual(findProduct(7), product);
});

test('el catálogo público sigue usando el endpoint público sin autorización', async () => {
  saveSession({
    accessToken: 'admin-token',
    refreshToken: 'r',
    user: { id: 'a-1', role: 'admin' },
  });
  let seen;
  setFetchForTests(async (url, init) => {
    const parsed = new URL(url);
    seen = {
      path: parsed.pathname,
      query: Object.fromEntries(parsed.searchParams),
      method: init.method,
      auth: init.headers.Authorization,
    };
    return reply(200, { items: [{ id: 9, imageUrl: '/publica.png' }], totalPages: 1 });
  });

  const products = await refreshProducts({ q: 'pollo' });

  assert.deepEqual(seen, {
    path: '/api/products',
    query: { query: 'pollo', page: '1', pageSize: '100' },
    method: 'GET',
    auth: undefined,
  });
  assert.deepEqual(findProduct(9), products[0]);
  assert.equal(products[0].image, '/publica.png');
});
