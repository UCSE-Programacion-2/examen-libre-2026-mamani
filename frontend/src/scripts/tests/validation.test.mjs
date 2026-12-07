import { test } from 'node:test';
import assert from 'node:assert/strict';
import {
  isValidName,
  isValidEmail,
  isValidPassword,
  validateRegistration,
  validateProduct,
} from '../../frontend/src/api/validation.js';

test('isValidName exige 3 caracteres sin contar espacios de los extremos', () => {
  assert.equal(isValidName('Ana'), true);
  assert.equal(isValidName('  Al  '), false);
  assert.equal(isValidName(''), false);
});

test('isValidEmail y isValidPassword: formato basico y minimo de 8', () => {
  assert.equal(isValidEmail('a@b.com'), true);
  assert.equal(isValidEmail('a b@c.com'), false);
  assert.equal(isValidPassword('12345678'), true);
  assert.equal(isValidPassword('1234567'), false);
});

test('validateRegistration: sin errores devuelve objeto vacio', () => {
  assert.deepEqual(
    validateRegistration({ name: 'Ana Pérez', email: 'ana@x.com', password: '12345678' }),
    {},
  );
});

test('validateRegistration: marca cada campo invalido', () => {
  const errors = validateRegistration({ name: 'Al', email: 'nope', password: '123' });
  assert.deepEqual(Object.keys(errors).sort(), ['email', 'name', 'password']);
});

test('validateRegistration: si llega confirm, debe coincidir con la contraseña', () => {
  assert.ok(
    validateRegistration({
      name: 'Ana',
      email: 'ana@x.com',
      password: '12345678',
      confirm: '12345679',
    }).confirm,
  );
  assert.deepEqual(
    validateRegistration({
      name: 'Ana',
      email: 'ana@x.com',
      password: '12345678',
      confirm: '12345678',
    }),
    {},
  );
});

test('validateProduct vive aqui: primer error o null', () => {
  assert.equal(
    validateProduct({ name: 'ab', price: 10, stock: 1 }),
    'El nombre debe tener al menos 3 caracteres.',
  );
  assert.equal(validateProduct({ name: 'Pan', price: 10, stock: 0 }), null);
});
