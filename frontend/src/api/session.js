/**
 * session.js — sesión para la interfaz: usuario actual y cierre de sesión.
 *
 * La lectura del usuario es sincrónica (menús y permisos visuales). El cierre de sesión avisa a la API
 * para revocar el refresh token; aunque la API falle, la sesión local se borra igual.
 */

import { request } from './http-client.js';
import { getSession, clearSession, currentUser } from './session-store.js';

/**
 * Usuario actual: { isAuthenticated, role, name, email }. Invitado si no hay sesión.
 * @returns {{isAuthenticated:boolean, role:string, name:string, email:string}}
 */
export function getUser() {
  return currentUser();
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
