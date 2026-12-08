/** Aplica el tema antes de pintar: es script clásico porque los módulos se difieren
 * y podrían ejecutarse después de los CSS, causando un parpadeo visible. */
(function iniciarTema() {
  try {
    const guardado = localStorage.getItem('cm_theme_v1');
    const tema =
      guardado === 'light' || guardado === 'dark'
        ? guardado
        : window.matchMedia('(prefers-color-scheme: dark)').matches
          ? 'dark'
          : 'light';
    document.documentElement.setAttribute('data-theme', tema);
  } catch {
    // Sin acceso a matchMedia o al DOM: queda el tema por defecto.
  }
})();
