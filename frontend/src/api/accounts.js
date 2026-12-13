/**
 * accounts.js — registro e ingreso contra la API.
 *
 * La validación de formato se hace antes de llamar (mensajes inmediatos). El hash de contraseñas,
 * el bloqueo por intentos fallidos y el rol son responsabilidad de la API.
 */

import { request, ApiError } from './http-client.js';
import { saveSession } from './session-store.js';
import { validateRegistration, isValidEmail } from './validation.js';

/**
 * Crea una cuenta de cliente y deja la sesión iniciada.
 * @param {{name:string, email:string, password:string}} data
 * @returns {Promise<{user:Object}|{error:{code:string, message:string}}>}
 */
export async function registerUser({ name, email, password }) {
  const cleanName = typeof name === 'string' ? name.trim() : '';
  const cleanEmail = typeof email === 'string' ? email.trim().toLowerCase() : '';
  const errors = validateRegistration({ name: cleanName, email: cleanEmail, password });
  if (errors.name) return { error: { code: 'INVALID_NAME', message: errors.name } };
  if (errors.email) return { error: { code: 'INVALID_EMAIL', message: errors.email } };
  if (errors.password) return { error: { code: 'INVALID_PASSWORD', message: errors.password } };
  return withSession(() =>
    request('POST', '/api/auth/register', {
      body: { name: cleanName, email: cleanEmail, password },
      auth: false,
    }),
  );
}

/**
 * Verifica credenciales en la API. Correo inexistente y clave incorrecta llegan con el mismo mensaje.
 * @param {{email:string, password:string}} data
 * @returns {Promise<{user:Object}|{error:{code:string, message:string, retryInSeconds?:number}}>}
 */
export async function loginUser({ email, password }) {
  const cleanEmail = typeof email === 'string' ? email.trim().toLowerCase() : '';
  if (!isValidEmail(cleanEmail))
    return { error: { code: 'INVALID_EMAIL', message: 'Ingresá un correo válido.' } };
  return withSession(() =>
    request('POST', '/api/auth/login', { body: { email: cleanEmail, password }, auth: false }),
  );
}

/**
 * Ejecuta una llamada de auth, guarda la sesión si sale bien y traduce el error a la forma que usan las vistas.
 * @param {() => Promise<Object>} call
 * @returns {Promise<{user:Object}|{error:{code:string, message:string, retryInSeconds?:number}}>}
 */
async function withSession(call) {
  try {
    const auth = await call();
    saveSession(auth);
    return { user: auth.user };
  } catch (err) {
    if (!(err instanceof ApiError)) throw err;
    const retryInSeconds = err.details?.retryInSeconds;
    return {
      error: {
        code: err.code,
        message: err.message,
        ...(retryInSeconds ? { retryInSeconds } : {}),
      },
    };
  }
}
