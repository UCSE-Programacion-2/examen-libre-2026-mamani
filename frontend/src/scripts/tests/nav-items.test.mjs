import { test } from 'node:test';
import assert from 'node:assert/strict';
import { getNavItems, accountItem } from '../../frontend/src/components/nav-items.js';

const ADMIN_IDS = ['admin-inventario', 'admin-ventas'];
const base = { prefix: '', pages: 'src/views/' };

test('visitante y cliente no ven ningún link de administración', () => {
  const guest = getNavItems({ ...base, user: { isAuthenticated: false, role: 'guest' } });
  const client = getNavItems({ ...base, user: { isAuthenticated: true, role: 'client' } });
  // Repite la comprobación para ambos roles, no solo para uno.
  for (const items of [guest, client]) {
    const ids = items.map((i) => i.id);
    // Exige que falte cada identificador administrativo: evita mostrar opciones indebidas.
    for (const adminId of ADMIN_IDS)
      assert.ok(!ids.includes(adminId), `${adminId} no debe aparecer`);
  }
});

test('administrador ve los dos links de administración', () => {
  const admin = getNavItems({ ...base, user: { isAuthenticated: true, role: 'admin' } });
  const ids = admin.map((i) => i.id);
  for (const adminId of ADMIN_IDS) assert.ok(ids.includes(adminId));
});

test('el link de cuenta cambia: Ingresar para visitante, Mi cuenta para sesión', () => {
  assert.deepEqual(accountItem({ pages: 'src/views/', user: { isAuthenticated: false } }), {
    href: 'src/views/auth/auth.html',
    label: 'Ingresar',
  });
  // Exige ruta y etiqueta de cuenta para clientes autenticados; evita enviarlos al ingreso.
  assert.deepEqual(
    accountItem({ pages: 'src/views/', user: { isAuthenticated: true, role: 'client' } }),
    { href: 'src/views/mi-cuenta/mi-cuenta.html', label: 'Mi cuenta' },
  );
});
