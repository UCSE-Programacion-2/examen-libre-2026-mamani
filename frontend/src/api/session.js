/**
 * session.js — SESIÓN ACTUAL: quién está usando el sitio y con qué rol.
 *
 * Guarda sólo datos públicos (nombre, correo, rol). La contraseña nunca llega acá:
 * la verifica accounts.js y después se descarta.
 *
 * Roles posibles:
 *   'guest'  → visitante sin sesión.
 *   'client' → cuenta creada desde "Crear cuenta" (siempre cliente).
 *   'admin'  → cuenta de administración (sembrada por el sistema, no se crea desde la web).
 */

import { KEYS, readJson, writeJson } from './json-store.js';

/** Usuario cuando nadie inició sesión. */
const GUEST_USER = { isAuthenticated: false, role: 'guest', name: '', email: '' };

/**
 * Devuelve el usuario actual; si nadie inició sesión, un invitado.
 * @returns {{isAuthenticated:boolean, role:string, name:string, email:string}}
 */
export function getUser() {
  return readJson(KEYS.USER, { ...GUEST_USER });
}

/**
 * Guarda la sesión. Copia sólo los campos públicos: si llegara una contraseña,
 * no se persiste.
 * @param {Object} user - { isAuthenticated, role, name, email }.
 */
export function saveUser(user) {
  const { isAuthenticated, role, name, email } = user;
  writeJson(KEYS.USER, { isAuthenticated, role, name, email });
}

/** Cierra la sesión volviendo a guardar al invitado. */
export function logoutUser() {
  // Reemplaza la sesión por una copia del invitado; sin guardarla no se cerraría.
  saveUser({ ...GUEST_USER });
}
