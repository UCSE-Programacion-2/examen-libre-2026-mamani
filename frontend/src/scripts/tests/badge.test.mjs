import { test } from 'node:test';
import assert from 'node:assert/strict';
import { badge, statusBadge } from '../../../src/components/badge.js';

test('badge arma el span con la variante y escapa el texto', () => {
  assert.equal(
    badge('accent', 'Combo & <x>').toString(),
    '<span class="badge badge--accent">Combo &amp; &lt;x&gt;</span>',
  );
});

test('badge acepta una clase extra opcional', () => {
  assert.equal(
    badge('info', 'Cliente', 'navbar__role').toString(),
    '<span class="badge badge--info navbar__role">Cliente</span>',
  );
});

test('statusBadge usa la variante segun el estado del pedido', () => {
  assert.match(statusBadge('Retirado').toString(), /badge--success/);
  assert.match(statusBadge('Listo para retirar').toString(), /badge--warning/);
  assert.match(statusBadge('En preparación').toString(), /badge--neutral/);
});
