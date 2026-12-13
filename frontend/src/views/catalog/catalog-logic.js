/**
 * catalog-logic.js: CALCULOS PUROS de la pantalla del catálogo.
 *
 * Traduce lo que el usuario eligió en la barra de filtros a los parámetros de GET /api/products.
 * No toca el DOM: se prueba con node --test (scripts/tests/catalog-logic.test.mjs).
 */

/** Productos por página. Coincide con el tamaño que pide la pantalla. */
export const PAGE_SIZE = 12;

/**
 * Opciones del selector de orden. `sortBy` y `sortDirection` son los nombres que acepta la API;
 * "Destacados" no manda orden y la API usa el id.
 */
export const SORT_OPTIONS = Object.freeze([
  { value: 'default', label: 'Destacados', sortBy: undefined, sortDirection: undefined },
  { value: 'name-asc', label: 'Nombre A-Z', sortBy: 'name', sortDirection: 'asc' },
  { value: 'price-asc', label: 'Precio: menor a mayor', sortBy: 'price', sortDirection: 'asc' },
  { value: 'price-desc', label: 'Precio: mayor a menor', sortBy: 'price', sortDirection: 'desc' },
  {
    value: 'protein-desc',
    label: 'Más proteína',
    sortBy: 'proteinasGramos',
    sortDirection: 'desc',
  },
]);

/**
 * Arma los filtros de la API a partir del estado de la pantalla.
 * Los valores neutros ("Todos", "Todas", 0, texto vacío) quedan como undefined y no viajan.
 *
 * @param {{query:string, rubro:string, categoria:string, minProteina:number, maxPrecio:number, sort:string}} state
 * @param {number} page - Página a pedir (desde 1).
 * @returns {{page:number, pageSize:number, query?:string, rubro?:string, categoria?:string, minProteina?:number, maxPrecio?:number, sortBy?:string, sortDirection?:string}}
 */
export function toApiFilters(state, page) {
  const option = SORT_OPTIONS.find((o) => o.value === state.sort) ?? SORT_OPTIONS[0];
  const query = state.query.trim();
  return {
    page,
    pageSize: PAGE_SIZE,
    query: query || undefined,
    rubro: state.rubro !== 'Todos' ? state.rubro : undefined,
    categoria: state.categoria !== 'Todas' ? state.categoria : undefined,
    minProteina: state.minProteina > 0 ? state.minProteina : undefined,
    maxPrecio: state.maxPrecio > 0 ? state.maxPrecio : undefined,
    sortBy: option.sortBy,
    sortDirection: option.sortDirection,
  };
}
