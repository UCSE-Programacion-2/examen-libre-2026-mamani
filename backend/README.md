# Backend API REST — Curl & Milanesa

Esta carpeta concentra el desarrollo de **Etapa 2 (Issues #9–#15)** y el ajuste de **CORS (Issue #16)** en arquitectura MVC.

## Estructura sugerida
* `config/db.js` — conexión Mongoose
* `models/` — `User.js`, `Product.js`
* `controllers/` — `auth.controller.js`, `products.controller.js`
* `routes/` — `auth.routes.js`, `products.routes.js`
* `middlewares/` — `auth.middleware.js`, `error.middleware.js`
* `scripts/seed.js` — carga inicial reproducible de usuarios ficticios y 12+ productos
* `server.js` — entrada principal de Express

## Comandos
```bash
npm install
cp .env.example .env
npm run seed
npm run dev
npm run lint
```
