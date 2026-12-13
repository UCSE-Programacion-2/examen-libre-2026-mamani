/**
 * http-client.js — cliente HTTP único del frontend.
 *
 * - Agrega el token Bearer cuando hay sesión.
 * - Si la API responde 401 y hay refresh token, rota la sesión una vez y reintenta la petición.
 * - Convierte los errores ProblemDetails (RFC 9457) en ApiError con `code` y el mensaje en español (`detail`).
 * - Sin dependencias externas. La función fetch se puede reemplazar en pruebas con setFetchForTests.
 */

import { API_BASE_URL } from './config.js';
import { getSession, getAccessToken, saveSession, clearSession } from './session-store.js';

/** Error de la API o de red, con código estable y mensaje listo para mostrar. */
export class ApiError extends Error {
  /**
   * @param {{status:number, code:string, message:string, details?:Object}} data
   */
  constructor({ status, code, message, details = {} }) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.code = code;
    this.details = details;
  }
}

/** Implementación de fetch en uso. Se cambia en pruebas. */
let fetchImpl = (...args) => globalThis.fetch(...args);

/**
 * Reemplaza fetch (solo para pruebas).
 * @param {Function|null} fn - Función compatible con fetch, o null para volver al original.
 */
export function setFetchForTests(fn) {
  fetchImpl = fn ?? ((...args) => globalThis.fetch(...args));
}

/**
 * Convierte la respuesta de error de la API en ApiError.
 * @param {number} status
 * @param {Object|null} problem - Cuerpo ProblemDetails o null.
 * @returns {ApiError}
 */
export function toApiError(status, problem) {
  const { code, detail, title, ...rest } = problem ?? {};
  return new ApiError({
    status,
    code: code ?? `HTTP_${status}`,
    message: detail ?? title ?? 'Ocurrió un error inesperado. Probá de nuevo.',
    details: rest,
  });
}

/**
 * Envía una petición sin manejar el resultado. Errores de red se convierten en NETWORK_ERROR.
 * @param {string} method
 * @param {string} path - Ruta que empieza con /api.
 * @param {{body?:*, auth?:boolean}} options
 * @returns {Promise<Response>}
 */
async function send(method, path, { body, auth = true } = {}) {
  const headers = { Accept: 'application/json' };
  if (body !== undefined) headers['Content-Type'] = 'application/json';
  const accessToken = getAccessToken();
  if (auth && accessToken) headers.Authorization = `Bearer ${accessToken}`;
  try {
    return await fetchImpl(`${API_BASE_URL}${path}`, {
      method,
      headers,
      // El refresh token viaja en la cookie HttpOnly: el navegador debe enviarla aun en peticiones cross-origin.
      credentials: 'include',
      body: body === undefined ? undefined : JSON.stringify(body),
    });
  } catch {
    throw new ApiError({
      status: 0,
      code: 'NETWORK_ERROR',
      message: 'No hay conexión con el servidor.',
    });
  }
}

/**
 * Rota la sesión con la cookie de refresh (el navegador la envía sola). Si falla, borra la sesión local.
 * @returns {Promise<boolean>} true si quedó una sesión nueva.
 */
async function refreshSession() {
  if (!getSession()) return false;
  const response = await send('POST', '/api/auth/refresh', { auth: false });
  if (!response.ok) {
    clearSession();
    return false;
  }
  saveSession(JSON.parse(await response.text()));
  return true;
}

/**
 * Petición JSON a la API. Devuelve el cuerpo parseado, o null si la respuesta es 204.
 * @param {string} method - GET, POST, PUT, PATCH o DELETE.
 * @param {string} path - Ruta que empieza con /api.
 * @param {{body?:*, auth?:boolean, retried?:boolean}} [options] - auth=false no envía token ni intenta refresh.
 * @returns {Promise<*>}
 * @throws {ApiError} Si la API responde error o no hay conexión.
 */
export async function request(method, path, options = {}) {
  const response = await send(method, path, options);
  if (
    response.status === 401 &&
    options.auth !== false &&
    !options.retried &&
    (await refreshSession())
  ) {
    return request(method, path, { ...options, retried: true });
  }
  if (response.status === 204) return null;
  const text = await response.text();
  let data;
  try {
    data = text ? JSON.parse(text) : null;
  } catch {
    // Cuerpo que no es JSON (por ejemplo, una página de error del servidor): se trata como sin detalle.
    data = null;
  }
  if (!response.ok) throw toApiError(response.status, data);
  return data;
}

/**
 * Sube un archivo como multipart/form-data (sin Content-Type manual: lo pone el navegador).
 * @param {string} path - Ruta que empieza con /api.
 * @param {File} file
 * @returns {Promise<*>} Cuerpo parseado de la respuesta.
 */
export async function uploadFile(path, file) {
  const form = new FormData();
  form.append('file', file);
  const accessToken = getAccessToken();
  const headers = {};
  if (accessToken) headers.Authorization = `Bearer ${accessToken}`;
  let response;
  try {
    response = await fetchImpl(`${API_BASE_URL}${path}`, {
      method: 'POST',
      headers,
      credentials: 'include',
      body: form,
    });
  } catch {
    throw new ApiError({
      status: 0,
      code: 'NETWORK_ERROR',
      message: 'No hay conexión con el servidor.',
    });
  }
  const data = await response.json().catch(() => null);
  if (!response.ok) throw toApiError(response.status, data);
  return data;
}
