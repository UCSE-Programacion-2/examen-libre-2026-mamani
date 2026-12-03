import js from '@eslint/js';
import globals from 'globals';
import eslintConfigPrettier from 'eslint-config-prettier';

export default [
  {
    ignores: ['node_modules/**', 'dist/**', 'build/**'],
  },
  js.configs.recommended,
  {
    files: ['**/*.{js,mjs,cjs}'],
    languageOptions: {
      ecmaVersion: 'latest',
      sourceType: 'module',
      globals: {
        ...globals.browser,
      },
    },
    rules: {
      // Permite console.log para debugging durante el aprendizaje
      'no-console': 'off',
      // Exige usar let/const en lugar de var (ES6+)
      'no-var': 'error',
      'prefer-const': 'warn',
      // Exige comparación estricta (=== y !==) para evitar conversiones implícitas
      eqeqeq: ['error', 'always'],
      // Advierte variables sin usar sin bloquear la ejecución (permite prefijo _)
      'no-unused-vars': ['warn', { argsIgnorePattern: '^_' }],
      // Advierte sobre alert/prompt/confirm nativos al pasar a UI dinámica
      'no-alert': 'warn',
    },
  },
  eslintConfigPrettier,
];
