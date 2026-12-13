/**
 * Página del catálogo público contra GET /api/products: filtros, orden y paginación del lado del servidor.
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
const { fetchCatalogPage, findProduct } = await import('../../api/products.js');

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

/** Página de la API (PagedResponse). */
function apiPage(
  items,
  { page = 1, pageSize = 12, totalCount = items.length, totalPages = 1 } = {},
) {
  return reply(200, { items, page, pageSize, totalCount, totalPages });
}

beforeEach(() => {
  store.clear();
  setFetchForTests(null);
});

test('fetchCatalogPage manda página, tamaño y todos los filtros con los nombres de la API', async () => {
  let params;
  setFetchForTests(async (url) => {
    params = new URL(url).searchParams;
    return apiPage([]);
  });

  await fetchCatalogPage({
    page: 2,
    pageSize: 12,
    query: 'pollo',
    rubro: 'rotiseria',
    categoria: 'viandas-fitness',
    minProteina: 40,
    maxPrecio: 12000,
    sortBy: 'price',
    sortDirection: 'desc',
  });

  assert.equal(params.get('page'), '2');
  assert.equal(params.get('pageSize'), '12');
  assert.equal(params.get('query'), 'pollo');
  assert.equal(params.get('rubro'), 'rotiseria');
  assert.equal(params.get('categoria'), 'viandas-fitness');
  assert.equal(params.get('minProteina'), '40');
  assert.equal(params.get('maxPrecio'), '12000');
  assert.equal(params.get('sortBy'), 'price');
  assert.equal(params.get('sortDirection'), 'desc');
});

test('fetchCatalogPage devuelve los items con imagen y los datos de paginación de la API', async () => {
  setFetchForTests(async () =>
    apiPage([apiProduct(1, { imageUrl: 'http://img/1.jpg' }), apiProduct(2)], {
      page: 1,
      totalCount: 30,
      totalPages: 3,
    }),
  );

  const result = await fetchCatalogPage({ page: 1 });

  assert.equal(result.items.length, 2);
  assert.equal(result.items[0].image, 'http://img/1.jpg');
  assert.equal(result.page, 1);
  assert.equal(result.totalCount, 30);
  assert.equal(result.totalPages, 3);
});

test('fetchCatalogPage suma los productos al caché para que el carrito los encuentre aunque sean de otra página', async () => {
  setFetchForTests(async () => apiPage([apiProduct(1)]));
  await fetchCatalogPage({ page: 1 });

  setFetchForTests(async () => apiPage([apiProduct(20)], { page: 2, totalPages: 2 }));
  await fetchCatalogPage({ page: 2 });

  assert.equal(findProduct(1)?.id, 1);
  assert.equal(findProduct(20)?.id, 20);
});

test('fetchCatalogPage no manda filtros vacíos', async () => {
  let params;
  setFetchForTests(async (url) => {
    params = new URL(url).searchParams;
    return apiPage([]);
  });

  await fetchCatalogPage({ page: 1, query: '', rubro: undefined, minProteina: undefined });

  assert.equal(params.has('query'), false);
  assert.equal(params.has('rubro'), false);
  assert.equal(params.has('minProteina'), false);
});
