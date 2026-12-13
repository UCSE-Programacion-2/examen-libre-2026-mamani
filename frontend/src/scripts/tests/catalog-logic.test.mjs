/**
 * Traducción del estado de la pantalla del catálogo a los filtros de GET /api/products.
 * Es lógica pura: no toca el DOM.
 */
import { test } from 'node:test';
import assert from 'node:assert/strict';

const { toApiFilters, SORT_OPTIONS, PAGE_SIZE } =
  await import('../../views/catalog/catalog-logic.js');

const empty = {
  query: '',
  rubro: 'Todos',
  categoria: 'Todas',
  minProteina: 0,
  maxPrecio: 0,
  sort: 'default',
};

test('los valores "Todos", "Todas", 0 y texto vacío no viajan como filtro', () => {
  const filters = toApiFilters(empty, 1);

  assert.equal(filters.query, undefined);
  assert.equal(filters.rubro, undefined);
  assert.equal(filters.categoria, undefined);
  assert.equal(filters.minProteina, undefined);
  assert.equal(filters.maxPrecio, undefined);
});

test('los filtros activos pasan con el nombre de la API y la búsqueda sin espacios sobrantes', () => {
  const filters = toApiFilters(
    {
      query: '  pollo  ',
      rubro: 'rotiseria',
      categoria: 'viandas-fitness',
      minProteina: 40,
      maxPrecio: 12000,
      sort: 'default',
    },
    1,
  );

  assert.equal(filters.query, 'pollo');
  assert.equal(filters.rubro, 'rotiseria');
  assert.equal(filters.categoria, 'viandas-fitness');
  assert.equal(filters.minProteina, 40);
  assert.equal(filters.maxPrecio, 12000);
});

test('la página y el tamaño de página van siempre, con PAGE_SIZE', () => {
  const filters = toApiFilters(empty, 3);

  assert.equal(filters.page, 3);
  assert.equal(filters.pageSize, PAGE_SIZE);
  assert.equal(PAGE_SIZE, 12);
});

test('el orden "Destacados" no manda sortBy y cada opción manda su campo y dirección', () => {
  assert.equal(toApiFilters(empty, 1).sortBy, undefined);

  const priceDesc = toApiFilters({ ...empty, sort: 'price-desc' }, 1);
  assert.equal(priceDesc.sortBy, 'price');
  assert.equal(priceDesc.sortDirection, 'desc');

  const protein = toApiFilters({ ...empty, sort: 'protein-desc' }, 1);
  assert.equal(protein.sortBy, 'proteinasGramos');
  assert.equal(protein.sortDirection, 'desc');
});

test('un valor de orden desconocido vuelve a "Destacados"', () => {
  const filters = toApiFilters({ ...empty, sort: 'inventado' }, 1);

  assert.equal(filters.sortBy, undefined);
  assert.equal(filters.sortDirection, undefined);
});

test('SORT_OPTIONS tiene valores únicos y solo campos que acepta la API', () => {
  const values = SORT_OPTIONS.map((o) => o.value);
  assert.equal(new Set(values).size, values.length);
  const allowed = new Set([undefined, 'name', 'price', 'proteinasGramos']);
  for (const option of SORT_OPTIONS) assert.ok(allowed.has(option.sortBy), option.value);
});
