import js from '@eslint/js';
import globals from 'globals';
import eslintConfigPrettier from 'eslint-config-prettier';

export default [
  {
    ignores: ['node_modules/**', 'dist/**', 'build/**', 'coverage/**'],
  },
  js.configs.recommended,
  {
    files: ['**/*.{js,mjs,cjs}'],
    languageOptions: {
      ecmaVersion: 'latest',
      sourceType: 'module',
      globals: {
        ...globals.node,
        ...globals.jest,
      },
    },
    rules: {
      // Permite console.log para logs del servidor y debugging
      'no-console': 'off',
      // Exige let/const y comparación estricta
      'no-var': 'error',
      'prefer-const': 'warn',
      eqeqeq: ['error', 'always'],
      // En Express los middlewares de error usan (err, req, res, next) aunque next no se invoque
      'no-unused-vars': ['warn', { argsIgnorePattern: '^_|^next$' }],
      // Permite usar _id propio de documentos en MongoDB / Mongoose
      'no-underscore-dangle': ['error', { allow: ['_id', '__dirname', '__filename'] }],
    },
  },
  eslintConfigPrettier,
];
