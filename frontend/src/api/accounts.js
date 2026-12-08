/**
 * accounts.js — CUENTAS LOCALES: registro, ingreso y hash de contraseñas.
 *
 * Seguridad (sólo del navegador, NO es seguridad real: no hay servidor):
 *   - La contraseña nunca se guarda; sólo sal y hash PBKDF2 (SHA-256, 210.000 vueltas).
 *   - Bloqueo local: 5 fallos seguidos bloquean 60 segundos.
 *   - Cuenta registrada desde la web: rol 'client' siempre.
 *   - Cuenta admin: sembrada una sola vez con la clave demo (ver DEMO_ADMIN_PASSWORD).
 */

import { KEYS, readJson, writeJson } from './json-store.js';
import { saveUser } from './session.js';
import { validateRegistration } from './validation.js';

/** Clave pública sólo para la cuenta de demostración. No protege datos reales. */
export const DEMO_ADMIN_PASSWORD = 'curl-admin-2026';

/** Cuántos fallos seguidos bloquean el ingreso y cuánto dura el bloqueo. */
// Estos límites determinan cuántos fallos bloquean el ingreso y durante cuánto tiempo.
const MAX_FAILURES = 5;
const LOCK_MS = 60000;

/**
 * Convierte bytes en base64 para guardar sal y hash como texto.
 * @param {Uint8Array} bytes - Bytes a codificar.
 * @returns {string} Texto base64.
 */
function toBase64(bytes) {
  return btoa(Array.from(bytes, (byte) => String.fromCharCode(byte)).join(''));
}

/**
 * Deriva 32 bytes con PBKDF2. Cambiar iteraciones o algoritmo invalida los hashes guardados.
 * @param {string} password - Clave, sólo en memoria.
 * @param {string} salt - Sal en base64.
 * @returns {Promise<string>} Hash en base64.
 */
async function hashPassword(password, salt) {
  const key = await crypto.subtle.importKey(
    'raw',
    new TextEncoder().encode(password),
    'PBKDF2',
    false,
    ['deriveBits'],
  );
  // Decodifica la sal; cambiar los parámetros de derivación invalida hashes anteriores.
  const bytes = Uint8Array.from(atob(salt), (char) => char.charCodeAt(0));
  const hash = await crypto.subtle.deriveBits(
    { name: 'PBKDF2', salt: bytes, iterations: 210000, hash: 'SHA-256' },
    key,
    256,
  );
  return toBase64(new Uint8Array(hash));
}

/**
 * Arma una cuenta con sal aleatoria de 16 bytes.
 * @param {string} name - Nombre visible.
 * @param {string} email - Correo ya normalizado.
 * @param {string} password - Clave en claro (sólo para calcular el hash).
 * @param {'client'|'admin'} role - Rol de la cuenta.
 * @returns {Promise<{name:string, email:string, role:string, salt:string, hash:string}>}
 */
async function makeAccount(name, email, password, role) {
  const salt = toBase64(crypto.getRandomValues(new Uint8Array(16)));
  // Devuelve los datos de la cuenta y el hash, nunca la contraseña en claro.
  return { name, email, role, salt, hash: await hashPassword(password, salt) };
}

/**
 * Lista de cuentas. La primera vez siembra el administrador demo.
 * Se relee después del await: otra pestaña pudo sembrar mientras se calculaba el hash.
 * @returns {Promise<Array<Object>>} Cuentas locales.
 */
async function getAccounts() {
  const existing = readJson(KEYS.USERS, null);
  if (Array.isArray(existing)) return existing;
  const admin = await makeAccount('Administrador', 'admin@jujuy.com', DEMO_ADMIN_PASSWORD, 'admin');
  // Relee tras la espera para no sobrescribir una lista creada por otra pestaña.
  const current = readJson(KEYS.USERS, null);
  if (Array.isArray(current)) return current;
  writeJson(KEYS.USERS, [admin]);
  return [admin];
}

/**
 * Crea una cuenta de CLIENTE y la deja con sesión iniciada.
 * @param {{name:string, email:string, password:string}} data - Datos del formulario.
 * @returns {Promise<{user:Object}|{error:{code:string, message:string}}>}
 */
export async function registerUser({ name, email, password }) {
  const cleanName = typeof name === 'string' ? name.trim() : '';
  const cleanEmail = typeof email === 'string' ? email.trim().toLowerCase() : '';
  const errors = validateRegistration({ name: cleanName, email: cleanEmail, password });
  if (errors.name) return { error: { code: 'INVALID_NAME', message: errors.name } };
  if (errors.email) return { error: { code: 'INVALID_EMAIL', message: errors.email } };
  if (errors.password) return { error: { code: 'INVALID_PASSWORD', message: errors.password } };

  const accounts = await getAccounts();
  if (accounts.some((account) => account.email === cleanEmail))
    return { error: { code: 'EMAIL_TAKEN', message: 'El correo ya está registrado.' } };

  // Rol fijo 'client': la web nunca crea administradores.
  const account = await makeAccount(cleanName, cleanEmail, password, 'client');
  // Releemos antes de guardar para no perder cuentas creadas durante el cálculo del hash.
  const latest = await getAccounts();
  if (latest.some((entry) => entry.email === cleanEmail))
    return { error: { code: 'EMAIL_TAKEN', message: 'El correo ya está registrado.' } };
  // Agrega y guarda la cuenta; sin persistirla se perdería al recargar.
  latest.push(account);
  writeJson(KEYS.USERS, latest);

  const user = {
    isAuthenticated: true,
    role: account.role,
    name: account.name,
    email: account.email,
  };
  saveUser(user);
  return { user };
}

/**
 * Verifica credenciales. Mismo mensaje para correo inexistente y clave incorrecta,
 * así no se puede averiguar qué correos existen.
 * @param {{email:string, password:string}} data - Credenciales.
 * @returns {Promise<{user:Object}|{error:{code:string, message:string, retryInSeconds?:number}}>}
 */
export async function loginUser({ email, password }) {
  const lock = readJson(KEYS.LOGIN_LOCK, { failures: 0, until: 0 });
  const now = Date.now();
  if (lock.until > now) {
    return {
      error: {
        code: 'LOCKED',
        message: 'Demasiados intentos. Esperá para volver a intentar.',
        retryInSeconds: Math.ceil((lock.until - now) / 1000),
      },
    };
  }
  if (lock.until) {
    lock.failures = 0;
    lock.until = 0;
  }

  const accounts = await getAccounts();
  const normalized = typeof email === 'string' ? email.trim().toLowerCase() : '';
  const account = accounts.find((entry) => entry.email === normalized);
  const salt = account ? account.salt : accounts[0]?.salt || 'AAAAAAAAAAAAAAAAAAAAAA==';
  const hash = await hashPassword(typeof password === 'string' ? password : '', salt);

  if (!account || hash !== account.hash) {
    lock.failures += 1;
    // Al alcanzar el límite fija el vencimiento del bloqueo local.
    if (lock.failures >= MAX_FAILURES) lock.until = Date.now() + LOCK_MS;
    writeJson(KEYS.LOGIN_LOCK, lock);
    return { error: { code: 'INVALID_CREDENTIALS', message: 'Correo o contraseña incorrectos.' } };
  }

  writeJson(KEYS.LOGIN_LOCK, { failures: 0, until: 0 });
  const user = {
    isAuthenticated: true,
    role: account.role,
    name: account.name,
    email: account.email,
  };
  saveUser(user);
  return { user };
}
