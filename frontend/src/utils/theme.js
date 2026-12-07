/**
 * theme.js — MODO CLARO / OSCURO.
 *
 * Qué hace:
 *   1. Decide qué tema usar: el que eligió la persona (guardado en localStorage)
 *      o, si nunca eligió, el que tiene configurado su sistema operativo.
 *   2. Aplica el tema poniendo el atributo data-theme="light" | "dark" en <html>.
 *      Las variables CSS de css/base/tokens.css cambian según ese atributo.
 *   3. Dibuja (vía layout.js) el botón del encabezado y lo mantiene sincronizado.
 *
 * Por qué con un atributo y no con clases en cada elemento:
 *   Cambiar una sola propiedad de <html> actualiza todo el sitio gracias a las
 *   variables CSS. No hace falta recorrer el DOM ni repintar tarjetas.
 *
 * Índice:
 *   - Constantes y lectura de preferencias
 *   - Aplicar el tema
 *   - Botón de cambio de tema
 */

/** Clave de localStorage donde se guarda la elección explícita de la persona. */
// Esta clave debe coincidir con la lectura temprana del tema para conservar la preferencia.
const STORAGE_KEY = 'cm_theme_v1';

/** Temas válidos. Cualquier otro valor guardado se ignora. */
const THEMES = ['light', 'dark'];

/**
 * Consulta de medios que indica si el sistema operativo pide tema oscuro.
 * matchMedia es una API nativa del navegador: evalúa una condición CSS en JavaScript.
 */
const systemDarkQuery = window.matchMedia('(prefers-color-scheme: dark)');

/**
 * Lee la elección guardada por la persona.
 * Si nunca eligió (o el valor es inválido), devuelve null.
 * Se envuelve en try/catch porque localStorage puede estar bloqueado (modo privado, cookies off).
 *
 * @returns {'light'|'dark'|null}
 */
function readSavedTheme() {
  try {
    const saved = localStorage.getItem(STORAGE_KEY);
    return THEMES.includes(saved) ? saved : null;
  } catch {
    return null;
  }
}

/**
 * Devuelve el tema que corresponde en este momento.
 * Prioridad: elección guardada > preferencia del sistema > claro.
 *
 * @returns {'light'|'dark'}
 */
export function getCurrentTheme() {
  return readSavedTheme() || (systemDarkQuery.matches ? 'dark' : 'light');
}

/**
 * Aplica un tema a toda la página cambiando el atributo data-theme de <html>.
 * Las variables de tokens.css se redefinen para [data-theme="dark"].
 *
 * @param {'light'|'dark'} theme - Tema a mostrar.
 */
export function applyTheme(theme) {
  document.documentElement.dataset.theme = theme;
}

/**
 * Actualiza el botón del encabezado para que diga qué va a pasar al tocarlo.
 * aria-label es lo que lee un lector de pantalla; el icono es sólo decorativo.
 *
 * @param {HTMLButtonElement} button - Botón #theme-toggle.
 * @param {'light'|'dark'} theme - Tema actualmente aplicado.
 */
function syncToggleButton(button, theme) {
  const isDark = theme === 'dark';
  button.setAttribute('aria-label', isDark ? 'Cambiar a tema claro' : 'Cambiar a tema oscuro');
  button.setAttribute('title', isDark ? 'Tema claro' : 'Tema oscuro');
  button.dataset.theme = theme; // el CSS usa este dato para mostrar sol o luna
}

/**
 * Conecta el botón #theme-toggle: al hacer clic alterna el tema y lo guarda.
 * Si el botón no existe en la página, no hace nada (no es un error).
 *
 * Además escucha cambios del sistema: si la persona nunca eligió un tema,
 * el sitio sigue al sistema (por ejemplo, al atardecer en modo automático).
 */
export function setupThemeToggle() {
  const button = document.getElementById('theme-toggle');
  if (!button) return;

  syncToggleButton(button, getCurrentTheme());

  button.addEventListener('click', () => {
    const next = getCurrentTheme() === 'dark' ? 'light' : 'dark';
    applyTheme(next);
    syncToggleButton(button, next);
    try {
      localStorage.setItem(STORAGE_KEY, next); // recordamos la elección para próximas visitas
    } catch {
      // Sin localStorage (modo privado o bloqueado): el tema vale solo para esta visita.
    }
  });

  // Si la persona nunca eligió tema, reaccionamos a cambios del sistema.
  systemDarkQuery.addEventListener('change', () => {
    if (readSavedTheme()) return;
    const theme = getCurrentTheme();
    applyTheme(theme);
    syncToggleButton(button, theme);
  });
}
