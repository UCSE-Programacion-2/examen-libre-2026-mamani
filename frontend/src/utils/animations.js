/**
 * animations.js — ANIMACIONES Y MICROINTERACCIONES con JavaScript puro.
 *
 * Qué hace:
 *   1. Aparición al hacer scroll: los elementos con data-reveal se animan cuando
 *      entran en pantalla (usa IntersectionObserver, una API nativa del navegador).
 *   2. Botón "Volver arriba": aparece al bajar y lleva al inicio de la página.
 *   3. Contadores animados: un número sube desde 0 hasta su valor (animateCounter).
 *
 * Reglas de accesibilidad:
 *   - Si la persona pidió reducir el movimiento (prefers-reduced-motion), no animamos:
 *     los elementos aparecen de golpe y el scroll salta sin deslizarse.
 *   - Animamos sólo transform y opacity: son las propiedades que el navegador puede
 *     dibujar sin recalcular el diseño, así que la animación es más fluida.
 *
 * Índice:
 *   - Preferencias de movimiento
 *   - Aparición al hacer scroll
 *   - Botón volver arriba
 *   - Contadores animados
 */

/**
 * Consulta de medios que indica si la persona pidió menos movimiento en su sistema.
 * Se crea una sola vez y se reutiliza.
 */
const reducedMotionQuery = window.matchMedia('(prefers-reduced-motion: reduce)');

/**
 * Indica si conviene animar. Devuelve false si la persona pidió reducir el movimiento.
 * @returns {boolean}
 */
export function motionAllowed() {
  return !reducedMotionQuery.matches;
}

/* ═════════════════════════════════════════════════════════════════════════
 * APARICIÓN AL HACER SCROLL
 * ═════════════════════════════════════════════════════════════════════════ */

/**
 * Marca como visibles los elementos [data-reveal] que ya están en pantalla
 * o que entran al hacer scroll. Cada elemento se observa una sola vez: al aparecer,
 * dejamos de vigilarlo para no gastar recursos.
 *
 * El CSS (css/components/cards.css) define cómo se ve el estado oculto y el visible.
 *
 * @param {ParentNode} [root=document] - Zona donde buscar los elementos (útil tras un re-dibujo).
 */
export function revealOnScroll(root = document) {
  const targets = root.querySelectorAll('[data-reveal]:not(.is-visible)');

  if (!motionAllowed() || !('IntersectionObserver' in window)) {
    targets.forEach((el) => el.classList.add('is-visible'));
    return;
  }

  const observer = new IntersectionObserver(
    (entries, obs) => {
      entries.forEach((entry) => {
        if (!entry.isIntersecting) return; // todavía no entró: seguimos esperando
        entry.target.classList.add('is-visible');
        obs.unobserve(entry.target); // ya apareció: dejamos de observarlo
      });
    },
    {
      threshold: 0.12, // se dispara cuando se ve al menos el 12 % del elemento
      rootMargin: '0px 0px -40px 0px', // se dispara un poquito antes de llegar al borde inferior
    },
  );

  targets.forEach((el) => observer.observe(el));
}

/* ═════════════════════════════════════════════════════════════════════════
 * BOTÓN VOLVER ARRIBA
 * ═════════════════════════════════════════════════════════════════════════ */

/** Cuántos píxeles hay que bajar antes de que aparezca el botón. */
const BACK_TO_TOP_THRESHOLD = 400;

/**
 * Crea el botón "Volver arriba" y lo conecta al scroll de la página.
 * - Aparece cuando la persona bajó más de BACK_TO_TOP_THRESHOLD píxeles.
 * - Al tocarlo sube al inicio (suave, o directo si reducen el movimiento).
 * - requestAnimationFrame agrupa los eventos de scroll: evitamos ejecutar
 *   la lógica decenas de veces por segundo.
 */
export function initBackToTop() {
  if (document.getElementById('back-to-top')) return;

  const button = document.createElement('button');
  button.id = 'back-to-top';
  button.type = 'button';
  button.className = 'back-to-top';
  button.hidden = true; // empieza oculto
  button.setAttribute('aria-label', 'Volver arriba');
  button.setAttribute('title', 'Volver arriba');
  // Flecha dibujada con SVG: aria-hidden porque el aria-label ya describe el botón.
  button.innerHTML = `
    <svg viewBox="0 0 24 24" width="20" height="20" fill="none" stroke="currentColor" stroke-width="2.4" aria-hidden="true">
      <path d="M12 19V5M5 12l7-7 7 7"></path>
    </svg>`;
  document.body.appendChild(button);

  let ticking = false; // true mientras hay un frame pendiente

  /** Muestra u oculta el botón según cuánto bajó la persona. */
  const update = () => {
    // Compara la posición con el umbral y libera el turno para otro cuadro.
    // Sin reiniciar ticking los siguientes scrolls no actualizarían el botón.
    button.hidden = window.scrollY < BACK_TO_TOP_THRESHOLD;
    ticking = false;
  };

  // Cada evento de scroll pide un frame; sólo uno a la vez.
  window.addEventListener(
    'scroll',
    () => {
      // Solo programa si no hay un cuadro pendiente; evita trabajo duplicado.
      if (!ticking) {
        ticking = true;
        requestAnimationFrame(update);
      }
    },
    { passive: true },
  ); // passive: le avisa al navegador que no vamos a cancelar el scroll

  // Al hacer clic ejecuta el desplazamiento; sin este listener el botón no subiría.
  button.addEventListener('click', () => {
    // "smooth" desliza; "auto" salta. Respetamos la preferencia de movimiento.
    window.scrollTo({ top: 0, behavior: motionAllowed() ? 'smooth' : 'auto' });
  });

  update(); // revisamos el estado inicial (por si la página ya se cargó bajada)
}

/* ═════════════════════════════════════════════════════════════════════════
 * CONTADORES ANIMADOS
 * ═════════════════════════════════════════════════════════════════════════ */

/**
 * Hace que un número suba desde 0 hasta el valor final en el elemento indicado.
 * Usa requestAnimationFrame: el navegador llama a nuestra función antes de cada
 * cuadro de pantalla (unas 60 veces por segundo), lo que da una animación suave.
 *
 * @param {HTMLElement} element - Elemento donde se escribe el número.
 * @param {number} target - Valor final.
 * @param {(value:number)=>string} [format=(v)=>String(Math.round(v))] - Cómo mostrar el número.
 * @param {number} [duration=800] - Duración total en milisegundos.
 */
export function animateCounter(
  element,
  target,
  format = (v) => String(Math.round(v)),
  duration = 800,
) {
  if (!motionAllowed()) {
    element.textContent = format(target);
    return;
  }

  const start = performance.now(); // momento en que empezó la animación

  /** Se ejecuta en cada cuadro de pantalla y dibuja el valor del momento. */
  const step = (now) => {
    // now es el tiempo del cuadro; limitar a 1 impide avanzar más allá del final.
    const progress = Math.min((now - start) / duration, 1); // de 0 a 1
    const eased = 1 - Math.pow(1 - progress, 3); // curva: arranca rápido y frena al final
    // Escribe el valor interpolado; sin esta asignación no se vería el contador.
    element.textContent = format(target * eased);
    if (progress < 1) requestAnimationFrame(step); // faltan cuadros: pedimos el siguiente
  };

  // Inicia la secuencia; step no devuelve un valor útil al llamador.
  requestAnimationFrame(step);
}
