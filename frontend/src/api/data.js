/**
 * data.js — constantes compartidas de la interfaz: etiquetas y estados de pedido.
 *
 * El catálogo, los pedidos y las cuentas ya no vienen de aquí: los entrega la API.
 * Cambiar una clave de categoría o de estado rompe filtros y mensajes: coordinar con el backend (docs/api-contract.md).
 */

/** Token de autoría del proyecto. Se muestra en el pie de página. */
export const AUTHOR_TOKEN = 'LIBRE2026-MAMANI-CM';

/** Etiqueta visible de cada categoría. La clave es la que espera la API. */
export const CATEGORY_LABELS = {
  'minutas-rotiseria': 'Minutas Rotisería',
  'viandas-fitness': 'Viandas Fitness',
  'gimnasio-pases': 'Gimnasio y Pases',
};

/** Etiqueta visible de cada rubro (área del negocio). */
export const RUBRO_LABELS = {
  rotiseria: 'Rotisería',
  gimnasio: 'Gimnasio',
};

/** Etiquetas de estado de pedido, tal como se muestran en la interfaz. */
export const ORDER_STATUS = Object.freeze({
  READY: 'Listo para retirar',
  PREPARING: 'En preparación',
  PICKED_UP: 'Retirado',
  CANCELLED: 'Cancelado',
});

/** Etiquetas en el orden de los selectores. */
export const ORDER_STATUSES = Object.values(ORDER_STATUS);

/** Código que espera la API para cada etiqueta de estado. */
export const ORDER_STATUS_CODE = Object.freeze({
  [ORDER_STATUS.READY]: 'READY',
  [ORDER_STATUS.PREPARING]: 'PREPARING',
  [ORDER_STATUS.PICKED_UP]: 'PICKED_UP',
  [ORDER_STATUS.CANCELLED]: 'CANCELLED',
});

/** Etiqueta de la interfaz para cada código de estado que devuelve la API. */
export const ORDER_STATUS_LABEL = Object.freeze(
  Object.fromEntries(Object.entries(ORDER_STATUS_CODE).map(([label, code]) => [code, label])),
);
