/**
 * Pruebas de GET /api/auth/me desde la capa de sesión, con un fetch falso (no requiere backend).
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

const { setFetchForTests } = await import('../../api/http-client.js');
const { saveSession, getSession } = await import('../../api/session-store.js');
const { refreshCurrentUser, getUser } = await import('../../api/session.js');

/** Respuesta mínima compatible con fetch. */
function reply(status, body) {
  return {
    ok: status >= 200 && status < 300,
    status,
    text: async () => (body === undefined ? '' : JSON.stringify(body)),
  };
}

/** Sesión iniciada con el usuario de prueba. */
function signIn() {
  saveSession({
    accessToken: 'access-1',
    refreshToken: 'refresh-1',
    accessTokenExpiresAtUtc: '2026-12-08T01:00:00Z',
    refreshTokenExpiresAtUtc: '2026-12-15T00:00:00Z',
    user: { id: 'u-1', name: 'Ana Vieyra', email: 'ana@jujuy.com', role: 'client' },
  });
}

beforeEach(() => {
  store.clear();
  setFetchForTests(null);
});

test('refreshCurrentUser pide GET /api/auth/me con el Bearer y actualiza el nombre de la sesión', async () => {
  signIn();
  let seenAuth;
  setFetchForTests(async (url, init) => {
    assert.equal(new URL(url).pathname, '/api/auth/me');
    assert.equal(init.method, 'GET');
    seenAuth = init.headers.Authorization;
    return reply(200, {
      id: 'u-1',
      name: 'Ana Vieyra Gómez',
      email: 'ana@jujuy.com',
      role: 'client',
    });
  });

  const user = await refreshCurrentUser();

  assert.equal(seenAuth, 'Bearer access-1');
  assert.equal(user.name, 'Ana Vieyra Gómez');
  assert.equal(getUser().name, 'Ana Vieyra Gómez');
  assert.equal(getSession().accessToken, 'access-1', 'los tokens no cambian');
});

test('refreshCurrentUser sin sesión no llama a la API y devuelve null', async () => {
  let calls = 0;
  setFetchForTests(async () => {
    calls += 1;
    return reply(200, {});
  });

  assert.equal(await refreshCurrentUser(), null);
  assert.equal(calls, 0);
});

test('si /api/auth/me responde 404 la cuenta ya no existe y la sesión local se borra', async () => {
  signIn();
  setFetchForTests(async () =>
    reply(404, { status: 404, code: 'NOT_FOUND', detail: 'La cuenta no existe.' }),
  );

  const user = await refreshCurrentUser();

  assert.equal(user.isAuthenticated, false);
  assert.equal(getSession(), null);
});

test('un error de red se propaga como NETWORK_ERROR y conserva la sesión', async () => {
  signIn();
  setFetchForTests(async () => {
    throw new TypeError('sin red');
  });

  await assert.rejects(refreshCurrentUser(), (err) => err.code === 'NETWORK_ERROR');
  assert.equal(getSession().user.name, 'Ana Vieyra');
});
