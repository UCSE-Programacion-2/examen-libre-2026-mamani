/**
 * session-store.js — guarda la sesión del navegador.
 *
 * Seguridad: el refresh token vive solo en una cookie HttpOnly que administra el navegador (el JavaScript no la puede leer).
 * El access token vive solo en memoria: al recargar la página se pierde y la próxima petición lo renueva con la cookie.
 * En localStorage solo queda el usuario público (nombre, correo, rol) para la interfaz. Nunca contraseñas.
 */

import { KEYS, readJson, writeJson, removeKey } from './json-store.js';

/** Usuario cuando nadie inició sesión. */
const GUEST = Object.freeze({ isAuthenticated: false, role: 'guest', name: '', email: '' });

/** Access token en memoria: se pierde al recargar y eso es intencional. */
let memoryAccessToken = null;
let memoryAccessExpiresAtUtc = null;

/**
 * Devuelve la sesión o null si nadie inició sesión. El accessToken sale de memoria.
 * @returns {{accessToken:string|null, accessTokenExpiresAtUtc:string|null, user:Object}|null}
 */
export function getSession() {
  const stored = readJson(KEYS.SESSION, null);
  if (!stored?.user) return null;
  // Limpia tokens guardados por versiones anteriores que sí los escribían en localStorage.
  if (stored.accessToken || stored.refreshToken) writeJson(KEYS.SESSION, { user: stored.user });
  return {
    accessToken: memoryAccessToken,
    accessTokenExpiresAtUtc: memoryAccessExpiresAtUtc,
    user: stored.user,
  };
}

/** Access token actual (memoria) o null. Sin sesión o tras recargar, es null hasta el próximo refresh. */
export function getAccessToken() {
  return memoryAccessToken;
}

/**
 * Guarda la respuesta de auth de la API. El access token queda en memoria; el usuario, en localStorage.
 * El refresh token no llega al JavaScript: la API lo envía en cookie HttpOnly.
 * @param {{user:Object, accessToken:string, accessTokenExpiresAtUtc:string}} auth
 */
export function saveSession(auth) {
  memoryAccessToken = auth.accessToken ?? null;
  memoryAccessExpiresAtUtc = auth.accessTokenExpiresAtUtc ?? null;
  writeJson(KEYS.SESSION, { user: auth.user });
}

/**
 * Reemplaza solo los datos públicos del usuario. No hace nada si no hay sesión.
 * @param {{id:string, name:string, email:string, role:string}} user
 */
export function updateSessionUser(user) {
  if (!getSession()) return;
  writeJson(KEYS.SESSION, { user });
}

/** Borra la sesión local (usuario y access token en memoria). No avisa al servidor: eso lo hace session.logoutUser. */
export function clearSession() {
  memoryAccessToken = null;
  memoryAccessExpiresAtUtc = null;
  removeKey(KEYS.SESSION);
}

/**
 * Usuario actual para la interfaz (menús, permisos visuales). Sincrónico.
 * La autorización real la hace la API con el token; esto solo decide qué mostrar.
 * @returns {{isAuthenticated:boolean, role:string, name:string, email:string}}
 */
export function currentUser() {
  const session = getSession();
  if (!session?.user) return { ...GUEST };
  return {
    isAuthenticated: true,
    role: session.user.role,
    name: session.user.name,
    email: session.user.email,
  };
}
