/**
 * products.js — catálogo desde la API con un caché en memoria para la interfaz.
 *
 * Flujo: las vistas llaman a `refreshProducts()` al cargar. Después, `getProducts()` y `findProduct()`
 * leen del caché de forma sincrónica (el carrito y los menús lo necesitan así). `fetchProduct()` consulta un producto puntual.
 * El campo `image` de cada producto es la URL pública que entrega la API (`imageUrl`).
 */

import { request, uploadFile } from './http-client.js';

/** Imagen de respaldo para productos sin foto (el logo del proyecto). */
const FALLBACK_IMAGE = 'assets/logo-curl-milanesa.png';

/** Caché del último catálogo cargado. */
let catalogCache = [];

/**
 * Convierte un producto de la API al formato que usa la interfaz.
 * @param {Object} p - Producto con los campos de la API (camelCase).
 * @returns {Object} Producto con `image` = URL pública.
 */
function toUi(p) {
  return { ...p, image: p.imageUrl || FALLBACK_IMAGE };
}

/**
 * Arma la query string con los nombres de parámetro de la API (categoria, minProteina, maxPrecio).
 * @param {{rubro?:string, categoria?:string, minProteina?:number, maxPrecio?:number, q?:string, sortBy?:string, sortDirection?:string}} filters
 * @returns {string} Query sin "?" o cadena vacía.
 */
export function toQuery(filters = {}) {
  const params = new URLSearchParams();
  for (const [key, value] of Object.entries(filters)) {
    if (value === undefined || value === null || value === '') continue;
    params.set(key, String(value));
  }
  return params.toString();
}

/**
 * Carga todas las páginas del catálogo con los filtros dados y reemplaza el caché.
 * @param {Object} [filters] - Filtros de la API (rubro, categoria, minProteina, maxPrecio, q, sortBy, sortDirection).
 * @returns {Promise<Object[]>} Productos cargados.
 * @throws {ApiError} Si la API o la red fallan.
 */
export async function refreshProducts(filters = {}) {
  const items = [];
  let page = 1;
  let totalPages;
  do {
    const query = toQuery({ ...filters, page, pageSize: 100 });
    const data = await request('GET', `/api/products?${query}`, { auth: false });
    items.push(...data.items);
    totalPages = data.totalPages;
    page += 1;
  } while (page <= totalPages);
  catalogCache = items.map(toUi);
  return catalogCache;
}

/**
 * Carga todas las páginas del catálogo de administración y reemplaza el caché.
 * @param {Object} [filters] - Filtros de la API (rubro, categoria, minProteina, maxPrecio, q, sortBy, sortDirection).
 * @returns {Promise<Object[]>} Productos cargados.
 * @throws {ApiError} Si la API o la red fallan.
 */
export async function refreshAdminProducts(filters = {}) {
  const items = [];
  let page = 1;
  let totalPages;
  do {
    const query = toQuery({ ...filters, page, pageSize: 100 });
    const data = await request('GET', `/api/admin/products?${query}`);
    items.push(...data.items);
    totalPages = data.totalPages;
    page += 1;
  } while (page <= totalPages);
  catalogCache = items.map(toUi);
  return catalogCache;
}

/**
 * Productos del último catálogo cargado (sincrónico). Llamar a refreshProducts() antes.
 * @returns {Object[]}
 */
export function getProducts() {
  return catalogCache;
}

/**
 * Busca un producto en el caché por id (sincrónico).
 * @param {number|string} productId
 * @returns {Object|undefined}
 */
export function findProduct(productId) {
  return catalogCache.find((p) => p.id === Number(productId));
}

/**
 * Consulta un producto puntual en la API. Devuelve undefined si no existe.
 * @param {number|string} productId
 * @returns {Promise<Object|undefined>}
 */
export async function fetchProduct(productId) {
  try {
    return toUi(await request('GET', `/api/products/${Number(productId)}`, { auth: false }));
  } catch (err) {
    if (err.status === 404) return undefined;
    throw err;
  }
}

/**
 * Crea un producto (solo admin). El campo image se envía vacío: la imagen se sube aparte con uploadProductImage.
 * @param {Object} payload - Campos del formulario (name, price, category, rubro, description, caloriasAprox, proteinasGramos, porcionOTipo, stock).
 * @returns {Promise<Object>} Producto creado.
 */
export async function createProduct(payload) {
  return toUi(await request('POST', '/api/admin/products', { body: { ...payload, image: '' } }));
}

/**
 * Actualiza un producto (solo admin). No envía `image`: la API conserva la imagen actual cuando el campo falta.
 * @param {number} productId
 * @param {Object} payload - Campos del formulario sin image (name, price, category, rubro, description, caloriasAprox, proteinasGramos, porcionOTipo, stock).
 * @returns {Promise<Object>}
 */
export async function updateProduct(productId, payload) {
  return toUi(await request('PUT', `/api/admin/products/${Number(productId)}`, { body: payload }));
}

/**
 * Elimina un producto (solo admin).
 * @param {number} productId
 * @returns {Promise<void>}
 */
export async function deleteProduct(productId) {
  await request('DELETE', `/api/admin/products/${Number(productId)}`);
}

/**
 * Sube la imagen de un producto (solo admin). Acepta JPG, PNG o WEBP de hasta 2 MB.
 * @param {number} productId
 * @param {File} file
 * @returns {Promise<Object>} Producto actualizado con su imageUrl.
 */
export async function uploadProductImage(productId, file) {
  return toUi(await uploadFile(`/api/admin/products/${Number(productId)}/image`, file));
}
