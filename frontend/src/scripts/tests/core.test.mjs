import { test, beforeEach } from 'node:test';
import assert from 'node:assert/strict';
import { webcrypto } from 'node:crypto';
import * as productsMod from '../../frontend/src/api/products.js';
import * as cartMod from '../../frontend/src/api/cart.js';
import * as ordersMod from '../../frontend/src/api/orders.js';
import * as sessionMod from '../../frontend/src/api/session.js';
import * as accountsMod from '../../frontend/src/api/accounts.js';
const storage = {
  ...productsMod,
  ...cartMod,
  ...ordersMod,
  ...sessionMod,
  ...accountsMod,
};
import * as utils from '../../frontend/src/utils/utils.js';
import * as validation from '../../frontend/src/api/validation.js';

const values = new Map();
globalThis.localStorage = {
  getItem: (key) => (values.has(key) ? values.get(key) : null),
  setItem: (key, value) => values.set(key, String(value)),
};
if (!globalThis.crypto) globalThis.crypto = webcrypto;
beforeEach(() => values.clear());

// Comprueba el límite de stock y el descuento exclusivo del combo.
test('carrito respeta stock y combo', () => {
  storage.saveCart([]);
  assert.equal(storage.addToCart(1, 100), true);
  assert.equal(storage.getCart()[0].qty, storage.findProduct(1).stock);
  assert.equal(storage.addToCart(1), false);
  assert.equal(storage.getCartSummary().discount, 0);
  storage.addToCart(10);
  const summary = storage.getCartSummary();
  assert.equal(summary.hasCombo, true);
  assert.equal(summary.discount, Math.round(summary.subtotal * 0.1));
});

test('venta y cancelación actualizan stock', () => {
  storage.saveCart([
    { productId: 1, qty: 2 },
    { productId: 10, qty: 1 },
  ]);
  const before = storage.getProducts();
  const { order } = storage.placeOrderFromCart(storage.getUser());
  assert.equal(storage.findProduct(1).stock, before.find((p) => p.id === 1).stock - 2);
  assert.equal(storage.findProduct(10).stock, before.find((p) => p.id === 10).stock - 1);
  assert.deepEqual(storage.getCart(), []);
  assert.equal(storage.updateOrderStatus(order.id, 'Cancelado').status, 'Cancelado');
  storage.updateOrderStatus(order.id, 'Cancelado');
  assert.deepEqual(storage.getProducts(), before);
  assert.equal(storage.updateOrderStatus('inexistente', 'Cancelado'), null);
});
test('stock insuficiente no modifica pedido, carrito ni inventario', () => {
  storage.saveCart([
    { productId: 1, qty: 1 },
    { productId: 10, qty: 999 },
  ]);
  const products = storage.getProducts();
  const orders = storage.getOrders();
  const cart = storage.getCart();
  assert.deepEqual(storage.placeOrderFromCart(storage.getUser()), {
    error: { code: 'OUT_OF_STOCK', productId: 10, available: storage.findProduct(10).stock },
  });
  assert.deepEqual(storage.getProducts(), products);
  assert.deepEqual(storage.getOrders(), orders);
  assert.deepEqual(storage.getCart(), cart);
});

test('validaciones de correo y contraseña', () => {
  assert.equal(validation.isValidEmail('a@b.com'), true);
  for (const value of ['', 'a@b', 'a b@c.com']) assert.equal(validation.isValidEmail(value), false);
  assert.equal(validation.isValidPassword('12345678'), true);
  assert.equal(validation.isValidPassword('1234567'), false);
});
test('registro y acceso con límite de intentos', async () => {
  const result = await storage.registerUser({
    name: 'Ana',
    email: 'ana@example.com',
    password: 'clave123',
  });
  assert.equal(result.user.email, 'ana@example.com');
  const stored = localStorage.getItem('cm_users_v1');
  assert.equal(stored.includes('clave123'), false);
  const record = JSON.parse(stored).find((u) => u.email === 'ana@example.com');
  assert.ok(record.hash && record.salt);
  assert.equal(
    (await storage.registerUser({ name: 'Ana', email: 'ana@example.com', password: 'clave123' }))
      .error.code,
    'EMAIL_TAKEN',
  );
  for (let i = 0; i < 5; i++) {
    const failure = await storage.loginUser({ email: 'ana@example.com', password: 'incorrecta' });
    // Verifica este resultado esperado: assert.equal(failure.error.code, 'INVALID_CREDENTIALS'); Si difiere, la prueba falla y señala una regresión.
    assert.equal(failure.error.code, 'INVALID_CREDENTIALS');
  }
  assert.equal(
    (await storage.loginUser({ email: 'ana@example.com', password: 'clave123' })).error.code,
    'LOCKED',
  );
});
test('inicio de sesión correcto guarda solo datos públicos', async () => {
  await storage.registerUser({ name: 'Ana', email: 'ana@example.com', password: 'clave123' });
  const result = await storage.loginUser({ email: 'ana@example.com', password: 'clave123' });
  assert.deepEqual(storage.getUser(), result.user);
  assert.deepEqual(Object.keys(result.user).sort(), ['email', 'isAuthenticated', 'name', 'role']);
});

test('un pedido cancelado es final: no vuelve a otro estado ni devuelve stock dos veces', () => {
  storage.saveCart([{ productId: 1, qty: 1 }]);
  const { order } = storage.placeOrderFromCart(storage.getUser());
  const afterSale = storage.findProduct(1).stock;
  storage.updateOrderStatus(order.id, 'Cancelado');
  assert.equal(storage.findProduct(1).stock, afterSale + 1);
  assert.equal(storage.updateOrderStatus(order.id, 'En preparación'), null);
  assert.equal(storage.findProduct(1).stock, afterSale + 1);
  assert.equal(storage.getOrders().find((o) => o.id === order.id).status, 'Cancelado');
});

test('una línea de producto borrado no bloquea el checkout', () => {
  storage.saveCart([
    { productId: 1, qty: 1 },
    { productId: 9999, qty: 1 },
  ]);
  const result = storage.placeOrderFromCart(storage.getUser());
  assert.ok(result.order, 'el pedido debe crearse con las líneas válidas');
  assert.equal(result.order.items.length, 1);
  assert.deepEqual(storage.getCart(), []);
});

test('el registro crea clientes; el admin demo es el único con rol admin', async () => {
  const reg = await storage.registerUser({
    name: 'Mateo',
    email: 'mateo@jujuy.com',
    password: 'clave-segura-1',
  });
  assert.equal(reg.user.role, 'client');
  const admin = await storage.loginUser({
    email: 'admin@jujuy.com',
    password: storage.DEMO_ADMIN_PASSWORD,
  });
  assert.equal(admin.user.role, 'admin');
});
