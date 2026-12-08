/**
 * data-list.js: pinta la misma lista en dos formas.
 * Escritorio: filas de tabla. Móvil: tarjetas (la tabla se oculta, ver tables.css).
 */

/**
 * @param {Object} options
 * @param {HTMLElement} options.tbody - Cuerpo de la tabla de escritorio.
 * @param {HTMLElement} options.cardList - Contenedor de las tarjetas de móvil.
 * @param {Array<Object>} options.items - Datos a mostrar.
 * @param {(item:Object) => SafeHtml} options.row - Plantilla de una fila <tr>.
 * @param {(item:Object) => SafeHtml} options.card - Plantilla de una tarjeta.
 */
export function renderDataList({ tbody, cardList, items, row, card }) {
  tbody.innerHTML = items.map(row).join('');
  cardList.innerHTML = items.map(card).join('');
}
