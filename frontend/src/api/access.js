/**
 * access.js — CONTROL DE ACCESO a páginas de administración.
 *
 * Responsabilidad única: decidir si la sesión actual es de administrador.
 * El control es sólo de interfaz (la sesión vive en localStorage): ver README, seguridad.
 */

import { getUser } from './session.js';

/**
 * Protege páginas de administración. Si el usuario no es admin, lo manda a la
 * pantalla 403 (acceso restringido). Debe llamarse ANTES de dibujar la página.
 *
 * @param {boolean} [isSubpage=true] - true si la página está en /pages (cambia la ruta del 403).
 * @returns {boolean} true si el usuario tiene permiso; false si fue redirigido.
 */
export function requireAdmin(isSubpage = true) {
  const user = getUser();
  if (!user.isAuthenticated || user.role !== 'admin') {
    window.location.href = isSubpage ? '../errores/403.html' : 'src/views/errores/403.html';
    // Indicamos al llamador que no debe continuar dibujando la página protegida.
    return false;
  }
  return true;
}
