/**
 * Filtros del catálogo público: refreshProducts() debe mandar los nombres que lee GET /api/products.
 * Usa un fetch falso (no requiere backend).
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
const { refreshProducts, refreshAdminProducts } = await import('../../api/products.js');

/** Respuesta mínima compatible con fetch. */
function reply(status, body) {
  return {
    ok: status >= 200 && status < 300,
    status,
    text: async () => (body === undefined ? '' : JSON.stringify(body)),
  };
}

/** Página vacía con una sola página. */
const emptyPage = reply(200, { items: [], page: 1, pageSize: 100, totalCount: 0, totalPages: 1 });

/** Devuelve la query de la última llamada como URLSearchParams. */
function capture() {
  const seen = { params: null, path: null };
  setFetchForTests(async (url) => {
    const parsed = new URL(url);
    seen.path = parsed.pathname;
    seen.params = parsed.searchParams;
    return emptyPage;
  });
  return seen;
}

beforeEach(() => {
  store.clear();
  setFetchForTests(null);
});

test('refreshProducts({ q }) manda el texto como query, el nombre que lee el endpoint público', async () => {
  const seen = capture();

  await refreshProducts({ q: 'milanesa' });

  assert.equal(seen.path, '/api/products');
  assert.equal(seen.params.get('query'), 'milanesa');
  assert.equal(seen.params.has('q'), false);
});

test('refreshProducts pasa rubro, categoria, minProteina, maxPrecio, sortBy y sortDirection con sus nombres', async () => {
  const seen = capture();

  await refreshProducts({
    rubro: 'rotiseria',
    categoria: 'minutas-rotiseria',
    minProteina: 30,
    maxPrecio: 9000,
    sortBy: 'price',
    sortDirection: 'desc',
  });

  assert.equal(seen.params.get('rubro'), 'rotiseria');
  assert.equal(seen.params.get('categoria'), 'minutas-rotiseria');
  assert.equal(seen.params.get('minProteina'), '30');
  assert.equal(seen.params.get('maxPrecio'), '9000');
  assert.equal(seen.params.get('sortBy'), 'price');
  assert.equal(seen.params.get('sortDirection'), 'desc');
});

test('los filtros vacíos no viajan en la URL', async () => {
  const seen = capture();

  await refreshProducts({ q: '', rubro: undefined, categoria: null });

  assert.equal(seen.params.has('query'), false);
  assert.equal(seen.params.has('rubro'), false);
  assert.equal(seen.params.has('categoria'), false);
});

test('refreshAdminProducts sigue enviando q, que es el nombre que lee el endpoint admin', async () => {
  const seen = capture();

  await refreshAdminProducts({ q: 'shaker' });

  assert.equal(seen.path, '/api/admin/products');
  assert.equal(seen.params.get('q'), 'shaker');
  assert.equal(seen.params.has('query'), false);
});
