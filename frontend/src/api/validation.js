/**
 * validation.js: UNICA fuente de reglas de validacion.
 *
 * La UI (formularios) y la capa de datos (accounts, products) usan estas mismas
 * funciones: una regla cambia en un solo lugar. Son puras: no tocan el DOM.
 */

export const MIN_NAME_LENGTH = 3;
export const MIN_PASSWORD_LENGTH = 8;

/** Nombre visible: al menos 3 caracteres sin contar espacios de los extremos. */
export function isValidName(value) {
  return typeof value === 'string' && value.trim().length >= MIN_NAME_LENGTH;
}

/** Formato basico de correo para UX. No es seguridad ni garantia de entrega. */
export function isValidEmail(value) {
  return typeof value === 'string' && /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value);
}

/** Contraseña: ocho caracteres o mas. Bajar el minimo acepta claves mas debiles. */
export function isValidPassword(value) {
  return typeof value === 'string' && value.length >= MIN_PASSWORD_LENGTH;
}

/**
 * Errores de un registro, por campo. Objeto vacio = todo valido.
 * confirm es opcional: si no llega (la capa de datos no lo recibe), no se revisa.
 * @param {{name:string, email:string, password:string, confirm?:string}} data
 * @returns {Object<string,string>} Mensaje por campo invalido.
 */
export function validateRegistration({ name, email, password, confirm }) {
  const errors = {};
  if (!isValidName(name)) errors.name = 'El nombre debe tener al menos 3 caracteres.';
  if (!isValidEmail(email)) errors.email = 'Ingresá un correo válido.';
  if (!isValidPassword(password))
    errors.password = 'La contraseña debe tener al menos 8 caracteres.';
  if (confirm !== undefined && (confirm !== password || !isValidPassword(confirm))) {
    errors.confirm = 'Las contraseñas no coinciden.';
  }
  return errors;
}

/**
 * Revisa los datos de un producto antes de guardarlo.
 * @param {{name:string, price:number, stock:number}} payload
 * @returns {string|null} Primer mensaje de error, o null si todo esta bien.
 */
export function validateProduct(payload) {
  if (payload.name.length < MIN_NAME_LENGTH) return 'El nombre debe tener al menos 3 caracteres.';
  if (!(payload.price > 0)) return 'El precio debe ser mayor a cero.';
  if (payload.stock < 0 || !Number.isInteger(payload.stock))
    return 'El stock debe ser un número entero, mayor o igual a cero.';
  return null;
}
