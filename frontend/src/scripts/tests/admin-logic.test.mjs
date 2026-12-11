import { test } from 'node:test';
import assert from 'node:assert/strict';
import {
  computeKpis,
  computeBestsellers,
  filterOrders,
} from '../../../src/views/admin-ventas/sales-logic.js';

const now = new Date();
const createdAtUtc = new Date(Date.UTC(now.getUTCFullYear(), now.getUTCMonth(), 1)).toISOString();

const orders = [
  {
    id: 'CM-1',
    createdAtUtc,
    customer: 'Lucía Aramayo',
    status: 'Listo para retirar',
    hasCombo: true,
    total: 6000,
    items: [{ productId: 1, name: 'Milanesa', qty: 2 }],
  },
  {
    id: 'CM-2',
    createdAtUtc,
    customer: 'Tomás Ruiz',
    status: 'Retirado',
    hasCombo: false,
    total: 4000,
    items: [
      { productId: 2, name: 'Bowl', qty: 1 },
      { productId: 1, name: 'Milanesa', qty: 1 },
    ],
  },
];

test('computeKpis: sin pedidos devuelve ceros sin dividir por cero', () => {
  assert.deepEqual(computeKpis([]), {
    totalVentas: 0,
    cantidadPedidos: 0,
    pendientes: 0,
    conCombo: 0,
    ticketPromedio: 0,
  });
});

test('computeKpis: suma ventas, cuenta pendientes y combos y calcula ticket promedio', () => {
  assert.deepEqual(computeKpis(orders), {
    totalVentas: 10000,
    cantidadPedidos: 2,
    pendientes: 1,
    conCombo: 1,
    ticketPromedio: 5000,
  });
});

test('computeBestsellers: suma unidades por producto, ordena y limita a 4', () => {
  const top = computeBestsellers(orders);
  assert.deepEqual(
    top.map((t) => [t.productId, t.qty]),
    [
      [1, 3],
      [2, 1],
    ],
  );
});

test('filterOrders: busca por cliente o numero de pedido sin importar mayusculas', () => {
  assert.deepEqual(
    filterOrders(orders, { query: 'lucía', status: 'Todos', type: 'Todos' }).map((o) => o.id),
    ['CM-1'],
  );
  assert.deepEqual(
    filterOrders(orders, { query: 'cm-2', status: 'Todos', type: 'Todos' }).map((o) => o.id),
    ['CM-2'],
  );
});

test('filterOrders: filtra por estado y tipo de compra', () => {
  assert.deepEqual(
    filterOrders(orders, { query: '', status: 'Retirado', type: 'Todos' }).map((o) => o.id),
    ['CM-2'],
  );
  assert.deepEqual(
    filterOrders(orders, { query: '', status: 'Todos', type: 'Combo' }).map((o) => o.id),
    ['CM-1'],
  );
  assert.deepEqual(
    filterOrders(orders, { query: '', status: 'Todos', type: 'Simple' }).map((o) => o.id),
    ['CM-2'],
  );
});
