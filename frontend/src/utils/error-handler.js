/**
 * error-handler.js — MANEJO CENTRALIZADO DE ERRORES Y CONEXIÓN.
 *
 * Qué hace:
 *   1. Atrapa errores de JavaScript que no se capturaron con try/catch
 *      (evento "error" de window) y promesas rechazadas sin catch
 *      (evento "unhandledrejection"). Muestra un mensaje amigable y deja el
 *      detalle técnico en la consola para quien desarrolla.
 *   2. Reemplaza las imágenes que no cargan por un fondo neutro, sin romper el diseño.
 *   3. Avisa cuando se pierde o se recupera la conexión a internet.
 *
 * Regla del proyecto: NUNCA ocultar un error en silencio. Siempre se registra en
 * console.error y, si afecta a la persona, se le avisa con un mensaje claro.
 * Lo que se muestra al usuario NO incluye detalles internos (rutas, stack, datos).
 *
 * Por qué no importa layout.js:
 *   layout.js importa este archivo; si este también importara layout.js habría un
 *   "import circular". Por eso recibimos la función de aviso (notify) por parámetro.
 */

/** Mensaje genérico para errores inesperados: no expone detalles técnicos. */
const GENERIC_MESSAGE = 'Algo no salió como esperábamos. Si el problema sigue, recargá la página.';

/** Id del aviso fijo que aparece arriba cuando no hay conexión. */
const OFFLINE_BANNER_ID = 'offline-banner';

/**
 * Crea (si no existe) el aviso de "sin conexión" y devuelve su elemento.
 * Se crea por JavaScript para que aparezca sólo cuando hace falta.
 *
 * @returns {HTMLElement} El aviso, oculto por defecto.
 */
function getOfflineBanner() {
  // Reutiliza el aviso existente para no duplicarlo.
  let banner = document.getElementById(OFFLINE_BANNER_ID);
  if (!banner) {
    banner = document.createElement('div');
    banner.id = OFFLINE_BANNER_ID;
    banner.className = 'offline-banner';
    banner.setAttribute('role', 'alert');
    banner.textContent = 'Sin conexión a internet. Podés seguir viendo lo que ya cargó.';
    banner.hidden = true;
    document.body.appendChild(banner);
  }
  return banner;
}

/**
 * Escucha errores de JavaScript no capturados y los informa al usuario.
 *
 * @param {(message:string)=>void} notify - Función que muestra un aviso (showToast de layout.js).
 */
function listenUncaughtErrors(notify) {
  window.addEventListener('error', (event) => {
    console.error('[error-handler] Error no capturado:', event.error || event.message);
    notify(GENERIC_MESSAGE);
  });

  window.addEventListener('unhandledrejection', (event) => {
    console.error('[error-handler] Promesa rechazada sin catch:', event.reason);
    notify(GENERIC_MESSAGE);
  });
}

/**
 * Reemplaza las imágenes rotas por un fondo neutro con la clase img--broken.
 *
 * Detalle importante: el evento "error" de una imagen NO sube por el DOM (no burbujea),
 * por eso lo escuchamos en la fase de captura (tercer parámetro en true): así lo recibe
 * document antes que la imagen.
 */
function listenBrokenImages() {
  document.addEventListener(
    'error',
    (event) => {
      const target = event.target;
      if (target instanceof HTMLImageElement) {
        console.warn('[error-handler] No se pudo cargar la imagen:', target.getAttribute('src'));
        target.classList.add('img--broken'); // el CSS muestra un fondo gris con el alt visible
      }
    },
    true,
  );
}

/**
 * Muestra u oculta el aviso de "sin conexión" según el evento del navegador.
 * navigator.onLine indica si el dispositivo tiene red. Es una pista, no una garantía:
 * un Wi-Fi conectado sin internet igual puede dar onLine = true.
 *
 * @param {(message:string)=>void} notify - Función para avisar que volvió la conexión.
 */
function listenConnection(notify) {
  const banner = getOfflineBanner();

  banner.hidden = navigator.onLine;

  window.addEventListener('offline', () => {
    banner.hidden = false;
  });

  window.addEventListener('online', () => {
    banner.hidden = true;
    notify('Volvimos a tener conexión.');
  });
}

/**
 * Activa todas las protecciones de errores y conexión. Se llama una sola vez por página
 * desde initLayout() (ver js/core/layout.js).
 *
 * @param {(message:string)=>void} notify - Función que muestra un aviso breve (toast).
 */
export function installGlobalErrorHandlers(notify) {
  listenUncaughtErrors(notify);
  listenBrokenImages();
  listenConnection(notify);
}
