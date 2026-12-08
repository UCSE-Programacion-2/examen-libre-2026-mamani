/**
 * error-page.js — LÓGICA COMÚN DE LAS PANTALLAS DE ERROR (pages/400.html … offline.html).
 *
 * Todas las pantallas de error cargan este mismo archivo. Hace tres cosas:
 *   1. Dibuja el encabezado y el pie compartidos (initLayout).
 *   2. Conecta los botones "Reintentar" (los que tienen el atributo data-retry).
 *   (El aviso de "sin conexión" lo maneja js/core/error-handler.js, desde initLayout.)
 *
 * Por qué usar data-retry en vez de onclick en el HTML:
 *   Un onclick="..." mezcla HTML con JavaScript y complica el mantenimiento.
 *   Con un atributo data-* el HTML sólo describe el botón y este archivo decide qué hace.
 */

import { initLayout } from '../../components/layout.js';

// 1) Encabezado y pie. isSubpage:true porque estas páginas viven en /pages.
initLayout({ activePage: '', isSubpage: true });

/**
 * Recarga la página actual. Es lo que hace "Reintentar": pedir de nuevo el recurso.
 * Se separa en una función con nombre para que quede claro qué hace el botón.
 */
function retryPage() {
  window.location.reload();
}

/*
 * Delegación de eventos: escuchamos los clics en todo el documento y buscamos
 * si el elemento tocado (o alguno de sus padres) tiene data-retry.
 * closest('[data-retry]') devuelve el primer ancestro (o él mismo) que lo tenga, o null.
 */
document.addEventListener('click', (event) => {
  const retryButton = event.target.closest('[data-retry]');
  if (!retryButton) return; // no era un botón de reintentar: no hacemos nada
  retryPage();
});
