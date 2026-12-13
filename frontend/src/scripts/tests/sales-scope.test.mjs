import { test } from 'node:test';
import assert from 'node:assert/strict';
import * as sales from '../../views/admin-ventas/sales-logic.js';
import { ORDER_STATUS } from '../../api/data.js';

const now = new Date('2026-12-15T12:00:00Z');
const order = (createdAtUtc, status, total = 100, hasCombo = false, items = []) => ({
  createdAtUtc,
  status,
  total,
  hasCombo,
  items,
});
const current = '2026-12-01T00:00:00Z';
const previous = '2026-11-30T23:59:59Z';
const next = '2027-01-01T00:00:00Z';

test('isInSalesScope: solo mes UTC actual sin cancelados', () => {
  assert.equal(sales.isInSalesScope(order(current, ORDER_STATUS.READY), now), true);
  assert.equal(sales.isInSalesScope(order(current, ORDER_STATUS.CANCELLED), now), false);
  assert.equal(sales.isInSalesScope(order(previous, ORDER_STATUS.READY), now), false);
  assert.equal(sales.isInSalesScope(order(next, ORDER_STATUS.READY), now), false);
});

test('computeKpis: calcula indicadores solo sobre el alcance', () => {
  const orders = [
    order(current, ORDER_STATUS.READY, 101, true),
    order(current, ORDER_STATUS.PICKED_UP, 200),
    order(current, ORDER_STATUS.CANCELLED, 1000, true),
    order(previous, ORDER_STATUS.READY, 1000, true),
  ];
  assert.deepEqual(sales.computeKpis(orders, now), {
    totalVentas: 301,
    cantidadPedidos: 2,
    pendientes: 1,
    conCombo: 1,
    ticketPromedio: 151,
  });
  assert.deepEqual(sales.computeKpis(orders.slice(2), now), {
    totalVentas: 0,
    cantidadPedidos: 0,
    pendientes: 0,
    conCombo: 0,
    ticketPromedio: 0,
  });
});

test('computeBestsellers: excluye cancelados y otros meses', () => {
  const item = (productId, name, qty) => ({ productId, name, qty });
  const orders = [
    order(current, ORDER_STATUS.READY, 100, false, [item(1, 'Milanesa', 2)]),
    order(current, ORDER_STATUS.PICKED_UP, 100, false, [item(2, 'Bowl', 1)]),
    order(current, ORDER_STATUS.CANCELLED, 100, false, [item(1, 'Milanesa', 10)]),
    order(previous, ORDER_STATUS.READY, 100, false, [item(3, 'Papas', 20)]),
  ];
  assert.deepEqual(sales.computeBestsellers(orders, 4, now), [
    item(1, 'Milanesa', 2),
    item(2, 'Bowl', 1),
  ]);
  assert.deepEqual(sales.computeBestsellers(orders, 1, now), [item(1, 'Milanesa', 2)]);
});

test('allowedNextStatuses: transiciones permitidas y estados finales', () => {
  assert.deepEqual(sales.allowedNextStatuses(ORDER_STATUS.PREPARING), [
    ORDER_STATUS.READY,
    ORDER_STATUS.CANCELLED,
  ]);
  assert.deepEqual(sales.allowedNextStatuses(ORDER_STATUS.READY), [
    ORDER_STATUS.PICKED_UP,
    ORDER_STATUS.CANCELLED,
  ]);
  assert.deepEqual(sales.allowedNextStatuses(ORDER_STATUS.PICKED_UP), []);
  assert.deepEqual(sales.allowedNextStatuses(ORDER_STATUS.CANCELLED), []);
  assert.deepEqual(sales.allowedNextStatuses('desconocido'), []);
});
