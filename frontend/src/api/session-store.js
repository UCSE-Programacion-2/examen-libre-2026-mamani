/**
 * session-store.js — guarda la sesión del navegador: tokens y datos públicos del usuario.
 *
 * Nunca guarda contraseñas. Los tokens viven en localStorage, así que cualquier script de la página podría leerlos:
 * por eso el frontend no admite HTML sin escapar (ver utils/html.js) y la CSP bloquea scripts externos.
 */

import { KEYS, readJson, writeJson, removeKey } from './json-store.js';

/** Usuario cuando nadie inició sesión. */
const GUEST = Object.freeze({ isAuthenticated: false, role: 'guest', name: '', email: '' });

/**
 * Devuelve la sesión guardada o null.
 * @returns {{accessToken:string, refreshToken:string, accessTokenExpiresAtUtc:string, refreshTokenExpiresAtUtc:string, user:Object}|null}
 */
export function getSession() {
  return readJson(KEYS.SESSION, null);
}

/**
 * Guarda la respuesta de auth de la API (tokens y usuario). Reemplaza la sesión anterior.
 * @param {{user:Object, accessToken:string, refreshToken:string, accessTokenExpiresAtUtc:string, refreshTokenExpiresAtUtc:string}} auth
 */
export function saveSession(auth) {
  writeJson(KEYS.SESSION, {
    accessToken: auth.accessToken,
    refreshToken: auth.refreshToken,
    accessTokenExpiresAtUtc: auth.accessTokenExpiresAtUtc,
    refreshTokenExpiresAtUtc: auth.refreshTokenExpiresAtUtc,
    user: auth.user,
  });
}

/**
 * Reemplaza solo los datos públicos del usuario y deja los tokens como están.
 * No hace nada si no hay sesión.
 * @param {{id:string, name:string, email:string, role:string}} user
 */
export function updateSessionUser(user) {
  const session = getSession();
  if (!session) return;
  writeJson(KEYS.SESSION, { ...session, user });
}

/** Borra la sesión local. No avisa al servidor: eso lo hace session.logoutUser. */
export function clearSession() {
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
  return { isAuthenticated: true, role: session.user.role, name: session.user.name, email: session.user.email };
}
