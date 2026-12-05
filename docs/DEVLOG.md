# Bitácora Técnica (DEVLOG) — Curl & Milanesa

* **Estudiante:** Gonzalo Mamani
* **Token de Autoría:** `LIBRE2026-MAMANI-CM`
* **Proyecto:** Curl & Milanesa (*Gimnasio & Rotisería de Minutas*)

> **Instrucciones:** Actualizá cada sección al cerrar su etapa correspondiente. Esta bitácora respalda tu trazabilidad y tu defensa oral del **17/12/2026 18:30 (presencial)**.

---

## Etapa 0 — Setup e Identidad (Issues #1–#2)
* **PRs cerrados:** `#1`
* **Resumen técnico y decisiones iniciales:**
  * Instalé los git hooks con `node scripts/install-git-hooks.mjs` (2 hooks instalados).
  * Catálogo base en `docs/catalogo-base.md`: 12 productos, 4 por categoría (8 de rotisería y 4 de gimnasio), con precios, valores nutricionales y stock ficticios.
  * En el catálogo muestro Porción, Duración y Unidad por separado para facilitar la lectura; en el modelo se mantiene el campo único `porcionOTipo` que exige la consigna.
* **Uso y validación de IA:**
  * Usé Claude (IA). Me ayudó en el maquetado o armado de archivos markdown
  * Verificación propia: a traves de la extension Markdown Preview pude validar el armado correcto del archivo

---

## Etapa 1 — Frontend Estático (Issues #3–#8)
* **PRs cerrados:** `#...`
* **Decisiones de UI / Accesibilidad (ADR-001):** *(Paleta elegida, estrategia Mobile First, pruebas de contraste WCAG 2.2 AA)*
* **Bloqueos resueltos:** *(Completar)*
* **Uso y validación de IA:** *(Completar)*

---

## Etapa 2 — Backend Core & API REST (Issues #9–#15)
* **PRs cerrados:** `#...`
* **Decisiones de Modelado NoSQL y Seguridad (ADR-002):** *(Estructura del schema `Product`, validaciones, hashing `bcryptjs`, estrategia `JWT` y anonimización Ley 25.326)*
* **Bloqueos resueltos:** *(Completar)*
* **Uso y validación de IA:** *(Completar)*

---

## Etapa 3 — Integración JS Vanilla (Issues #16–#21)
* **PRs cerrados:** `#...`
* **Decisiones de Integración Cliente-Servidor (ADR-003):** *(Configuración CORS, diseño de `api.js`, manejo de sesión, implementación del **Combo Pump & Mila (-10%)** y CRUD Admin)*
* **Bloqueos resueltos:** *(Completar)*
* **Uso y validación de IA:** *(Completar)*
