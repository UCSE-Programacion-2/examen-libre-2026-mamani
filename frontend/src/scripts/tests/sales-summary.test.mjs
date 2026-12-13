/**
 * Pruebas de GET /api/admin/sales/summary desde la capa de ventas, con un fetch falso (no requiere backend).
 */
import { test, beforeEach } from 'node:test';
import assert from 'node:assert/strict';

// localStorage mínimo para ejecutar los módulos fuera del navegador.
const store = new Map();
globalThis.localStorage = {
  getItem: (key) => (store.has(key) ? store.get(key) : null),
  setItem: (key, value) => store.set(key, String(value)),
  removeItem: (key) => store.delete(key),
};

const { setFetchForTests, ApiError } = await import('../../api/http-client.js');
const { saveSession } = await import('../../api/session-store.js');
const { getSalesSummary } = await import('../../api/sales.js');

/** Respuesta mínima compatible con fetch. */
function reply(status, body) {
  return {
    ok: status >= 200 && status < 300,
    status,
    text: async () => (body === undefined ? '' : JSON.stringify(body)),
  };
}

/** Resumen con la forma SalesSummaryResponse de la API. */
const apiSummary = {
  totalVentas: 45000,
  cantidadPedidos: 6,
  pendientes: 2,
  conCombo: 3,
  ticketPromedio: 7500,
  bestsellers: [{ productId: 1, name: 'Milanesa Napolitana Proteica', qty: 9 }],
};

beforeEach(() => {
  store.clear();
  setFetchForTests(null);
});

test('getSalesSummary pide GET /api/admin/sales/summary con limitBestsellers y el Bearer de admin', async () => {
  saveSession({
    accessToken: 'admin-token',
    refreshToken: 'r',
    user: { id: 'a-1', name: 'Admin', email: 'admin@x.test', role: 'admin' },
  });
  let seen;
  setFetchForTests(async (url, init) => {
    seen = {
      path: new URL(url).pathname,
      query: new URL(url).searchParams.get('limitBestsellers'),
      method: init.method,
      auth: init.headers.Authorization,
    };
    return reply(200, apiSummary);
  });

  const summary = await getSalesSummary(4);

  assert.deepEqual(seen, {
    path: '/api/admin/sales/summary',
    query: '4',
    method: 'GET',
    auth: 'Bearer admin-token',
  });
  assert.equal(summary.totalVentas, 45000);
  assert.equal(summary.bestsellers[0].name, 'Milanesa Napolitana Proteica');
});

test('getSalesSummary usa 4 bestsellers por defecto, igual que la API', async () => {
  let query;
  setFetchForTests(async (url) => {
    query = new URL(url).searchParams.get('limitBestsellers');
    return reply(200, apiSummary);
  });

  await getSalesSummary();

  assert.equal(query, '4');
});

test('getSalesSummary sin permiso de admin lanza ApiError FORBIDDEN con el código de la API', async () => {
  setFetchForTests(async () =>
    reply(403, { status: 403, code: 'FORBIDDEN', detail: 'No tenés permiso para esta acción.' }),
  );

  await assert.rejects(getSalesSummary(), (err) => {
    assert.ok(err instanceof ApiError);
    assert.equal(err.status, 403);
    return true;
  });
});
