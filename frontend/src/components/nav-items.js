/**
 * nav-items.js — LINKS DEL MENÚ según el rol de la sesión.
 *
 * Función PURA: recibe datos y devuelve una lista. No toca el DOM, por eso se puede
 * probar con node:test (ver tests/nav-items.test.mjs).
 *
 * Regla de seguridad de interfaz: los links de administración sólo se devuelven
 * si el rol es 'admin'. Un cliente o un visitante no los ve ni en el menú ni en el pie.
 */

/**
 * Link de la cuenta: "Ingresar" para visitantes, "Mi cuenta" para cualquier sesión.
 * @param {{pages:string, user:Object}} options - Carpeta de páginas y usuario.
 * @returns {{href:string, label:string}}
 */
export function accountItem({ pages, user }) {
  return user.isAuthenticated
    ? { href: `${pages}mi-cuenta/mi-cuenta.html`, label: 'Mi cuenta' }
    : { href: `${pages}auth/auth.html`, label: 'Ingresar' };
}

/**
 * Arma los links del menú.
 * - activeFor: valores de activePage que marcan este link como "página actual".
 * - desktop / mobile: en qué menú aparece.
 *
 * @param {{prefix:string, pages:string, user:Object}} options
 *        prefix: ruta hacia la raíz ("" o "../"); pages: carpeta de páginas internas.
 * @returns {Array<Object>} Links visibles para ese usuario.
 */
export function getNavItems({ prefix, pages, user }) {
  // Reutilizamos la elección de cuenta para no duplicar su regla.
  const cuenta = accountItem({ pages, user });
  const items = [
    {
      id: 'catalogo',
      href: `${prefix}index.html`,
      label: 'Catálogo',
      activeFor: ['catalogo'],
      desktop: true,
      mobile: true,
    },
    {
      id: 'cuenta',
      href: cuenta.href,
      label: cuenta.label,
      activeFor: ['auth', 'mi-cuenta'],
      desktop: true,
      mobile: true,
    },
  ];

  if (user.isAuthenticated && user.role === 'admin') {
    items.push(
      {
        id: 'admin-inventario',
        href: `${pages}admin-inventario/admin-inventario.html`,
        label: 'Inventario',
        activeFor: ['admin'],
        desktop: true,
        mobile: true,
      },
      {
        id: 'admin-ventas',
        href: `${pages}admin-ventas/admin-ventas.html`,
        label: 'Ventas y clientes',
        activeFor: ['admin-ventas'],
        desktop: true,
        mobile: true,
      },
    );
  }
  return items;
}
