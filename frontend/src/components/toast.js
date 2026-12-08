/**
 * toast.js — NOTIFICACIONES breves (toast) que aparecen abajo a la derecha.
 *
 * Responsabilidad única: mostrar y ocultar un mensaje. No sabe qué pasó en la app;
 * quien llama decide el texto.
 */

/** Id del temporizador que oculta el toast. Guardarlo permite reiniciarlo si llega otro mensaje. */
// Conservamos el identificador entre llamadas; sin él no podríamos cancelar el aviso anterior.
let toastTimer = null;

/**
 * Muestra un mensaje breve flotando abajo a la derecha, durante 2,8 segundos.
 * Si ya hay uno visible, lo reemplaza y reinicia el tiempo.
 *
 * @param {string} message - Texto a mostrar. Se inserta como texto (textContent), no como HTML.
 */
export function showToast(message) {
  let toast = document.getElementById('app-toast');
  if (!toast) {
    toast = document.createElement('div');
    toast.id = 'app-toast';
    toast.className = 'toast';
    toast.setAttribute('role', 'status');
    toast.setAttribute('aria-live', 'polite');
    document.body.appendChild(toast);
  }

  // Insertamos texto literal, no HTML, para evitar interpretarlo como etiquetas.
  toast.textContent = message;
  toast.hidden = false;

  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => {
    toast.hidden = true;
  }, 2800);
}
