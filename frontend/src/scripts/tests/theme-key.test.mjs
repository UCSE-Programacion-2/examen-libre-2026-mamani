import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';

// theme-boot.js es un script clasico (sin import) y repite la clave de theme.js.
// Esta prueba evita que las dos copias se separen.
const THEME_JS = new URL('../../frontend/src/utils/theme.js', import.meta.url);
const BOOT_JS = new URL('../../frontend/src/utils/theme-boot.js', import.meta.url);

test('theme.js y theme-boot.js usan la misma clave de tema', () => {
  const themeKey = readFileSync(THEME_JS, 'utf8').match(/const STORAGE_KEY = '([^']+)'/);
  const bootKey = readFileSync(BOOT_JS, 'utf8').match(/localStorage\.getItem\('([^']+)'\)/);
  assert.ok(themeKey, 'theme.js debe declarar STORAGE_KEY');
  assert.ok(bootKey, 'theme-boot.js debe leer la clave');
  assert.equal(bootKey[1], themeKey[1]);
});
