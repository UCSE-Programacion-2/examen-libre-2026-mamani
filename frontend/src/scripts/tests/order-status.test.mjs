import { test } from 'node:test';
import assert from 'node:assert/strict';
import { ORDER_STATUS, ORDER_STATUSES } from '../../frontend/src/api/data.js';

test('ORDER_STATUS usa las etiquetas que ve la persona', () => {
  assert.deepEqual(ORDER_STATUS, {
    READY: 'Listo para retirar',
    PREPARING: 'En preparación',
    PICKED_UP: 'Retirado',
    CANCELLED: 'Cancelado',
  });
});

test('ORDER_STATUSES conserva el orden de los selectores', () => {
  assert.deepEqual(ORDER_STATUSES, [
    'Listo para retirar',
    'En preparación',
    'Retirado',
    'Cancelado',
  ]);
});
