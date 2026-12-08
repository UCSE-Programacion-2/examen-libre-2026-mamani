/**
 * utils.js — FUNCIONES AUXILIARES puras.
 *
 * "Pura" significa: no lee ni guarda datos, y para la misma entrada siempre devuelve
 * la misma salida. Por eso es el lugar más seguro para ponerlas.
 *
 * Contenido:
 *   formatARS()       → número → texto de precio ("$9.800")
 *   escapeHtml()      → texto → texto seguro para meter en HTML (evita inyección XSS)
 *   resolveImgPath()  → corrige la ruta de una imagen según la profundidad de la página
 */

/**
 * Da formato de pesos argentinos a un número.
 * Ejemplo: formatARS(9800) → "$9.800"
 *
 * @param {number|string} amount - Monto a formatear.
 * @returns {string} Monto con símbolo $ y separador de miles con punto.
 */
export const formatARS = (amount) =>
  '$' + Number(amount).toLocaleString('es-AR', { maximumFractionDigits: 0 });

/**
 * Tabla de caracteres peligrosos en HTML y su versión segura.
 * Ejemplo: '<' se convierte en '&lt;' para que el navegador lo muestre como texto
 * y no lo interprete como una etiqueta.
 */
const HTML_ESCAPES = {
  '&': '&amp;',
  '<': '&lt;',
  '>': '&gt;',
  '"': '&quot;',
  "'": '&#39;',
};

/**
 * Escapa un valor para insertarlo de forma segura dentro de HTML.
 * SIEMPRE usar esta función cuando un dato viene del usuario (nombre, descripción,
 * email, etc.) y se mete en una plantilla con innerHTML.
 *
 * Ejemplo: escapeHtml('<img onerror=alert(1)>') → '&lt;img onerror=alert(1)&gt;'
 *
 * @param {unknown} value - Cualquier valor. null/undefined se convierten en "".
 * @returns {string} Texto con los caracteres peligrosos reemplazados.
 */
export function escapeHtml(value) {
  // String(...) → nos aseguramos de trabajar con texto.
  return String(value ?? '').replace(/[&<>"']/g, (ch) => HTML_ESCAPES[ch]);
}

/** Exige una contraseña de al menos ocho caracteres. @param {unknown} value - Clave. @returns {boolean} Si cumple el mínimo. */
/**
 * Ajusta la ruta de una imagen según dónde esté la página que la muestra.
 * Desde src/views/ agrega ../../; deja intactas las URL externas y rutas ya ajustadas.
 * @param {string} src - Ruta original de la imagen.
 * @param {boolean} [isSubpage=false] - Si la página está dentro de /pages.
 * @returns {string} Ruta lista para usar en el atributo src.
 */
export function resolveImgPath(src, isSubpage = false) {
  if (!src) return ''; // sin imagen → cadena vacía
  if (src.startsWith('http') || src.startsWith('data:') || src.startsWith('../')) return src;
  src = src.replace(/^images\//, 'assets/');
  // Omitir el prefijo puede romper imágenes cargadas desde src/views/.
  return isSubpage ? `../../../${src}` : src;
}
