/**
 * session.js — sesión para la interfaz: usuario actual y cierre de sesión.
 *
 * La lectura del usuario es sincrónica (menús y permisos visuales). El cierre de sesión avisa a la API
 * para revocar el refresh token; aunque la API falle, la sesión local se borra igual.
 */

import { request, ApiError } from './http-client.js';
import { getSession, clearSession, currentUser, updateSessionUser } from './session-store.js';

/**
 * Usuario actual: { isAuthenticated, role, name, email }. Invitado si no hay sesión.
 * @returns {{isAuthenticated:boolean, role:string, name:string, email:string}}
 */
export function getUser() {
  return currentUser();
}

/**
 * Trae el usuario desde GET /api/auth/me y actualiza los datos guardados en la sesión.
 * Si la cuenta ya no existe (404), borra la sesión local. Sin sesión no hace ninguna llamada.
 * Los errores de red se propagan para que la vista conserve los datos locales.
 * @returns {Promise<{isAuthenticated:boolean, role:string, name:string, email:string}|null>}
 *          null si no hay sesión.
 */
export async function refreshCurrentUser() {
  if (!getSession()) return null;
  try {
    const me = await request('GET', '/api/auth/me');
    updateSessionUser({ id: me.id, name: me.name, email: me.email, role: me.role });
  } catch (err) {
    if (err instanceof ApiError && err.status === 404) clearSession();
    else throw err;
  }
  return getUser();
}

/**
 * Cierra la sesión: revoca el refresh token en la API y borra la sesión local.
 * @returns {Promise<void>}
 */
export async function logoutUser() {
  const session = getSession();
  try {
    if (session?.refreshToken) {
      await request('POST', '/api/auth/logout', { body: { refreshToken: session.refreshToken }, auth: false });
    }
  } catch {
    // Si la red falla, el token expira solo; la sesión local se borra de todos modos.
  } finally {
    clearSession();
  }
}
