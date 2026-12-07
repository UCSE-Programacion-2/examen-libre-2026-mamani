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
* **PRs cerrados:** `#2`
* **Decisiones de UI / Accesibilidad (ADR-001):**
  * **Vistas:** maquetado funcional en HTML5 semántico de las vistas del proyecto:
    * `frontend/index.html` (catálogo)
    * `frontend/src/views/producto/producto.html` (detalle de producto)
    * `frontend/src/views/carrito/carrito.html` (carrito)
    * `frontend/src/views/auth/auth.html` (ingreso y registro)
    * `frontend/src/views/admin-inventario/admin-inventario.html` y `frontend/src/views/admin-ventas/admin-ventas.html` (backoffice, en lugar de un único `admin.html`)
    * Además: `mi-cuenta/mi-cuenta.html`, 9 pantallas de error (`400`, `401`, `403`, `404`, `429`, `500`, `502`, `503`, `504`) y `offline.html`.
  * **Paleta** (definida en `frontend/styles/base/tokens.css`):
    * Fondo de página: `#faf8f5` (`--color-bg`). Superficies de tarjetas y formularios: `#ffffff` (`--color-surface`).
    * Texto principal: `#1c1917` (`--color-text`). Texto secundario: `#57534e`. Texto atenuado: `#78716c`.
    * Acento principal (marca, botones, enlaces): rojo `#b71c1c` (`--color-primary`), hover `#991515`.
    * Secundario (navbar, footer, bloques oscuros): `#1c1917` (`--color-secondary`).
    * Acento secundario (títulos de footer, íconos destacados, promociones): ámbar `#f59e0b` (`--color-accent`), con su versión suave `#fef3c7`.
    * Estados: éxito `#15803d`, error `#b91c1c`, advertencia `#b45309`, info `#1d4ed8`.
    * Foco: `#f59e0b` (`--color-focus`).
    * Tema oscuro: `:root[data-theme="dark"]` redefine fondos, texto y superficies; el rojo de marca sube a `#dc2626`.
  * **Tipografía** (`--font-display` y `--font-body` en `tokens.css`):
    * Títulos y marca: **Barlow Condensed** (respaldo: Oswald, Impact, sans-serif).
    * Texto y UI: **Inter** (respaldo: Plus Jakarta Sans, system-ui).
    * Escala de tamaños en `rem`, de `--text-xs` (0,75rem) a `--text-5xl` (3,5rem). En pantallas ≥1440px los `h1` suben a `--text-5xl` y en ≥1920px a `4rem`.
  * **Mobile First:** el CSS base es de una columna y se agranda con `min-width`. Breakpoints reales:
    * `480px` (solo ajuste de grillas a una columna en `global.css`).
    * `640px` (40rem): catálogo pasa a 2 columnas, formularios de filtros a 2 columnas, pantallas de error a acciones en fila.
    * `768px` (48rem): encabezado y pie en modo escritorio, detalle de producto a 2 columnas, auth a 2 columnas.
    * `1024px` (64rem): catálogo a **4 columnas**, filtros en una sola fila, carrito a 2 columnas (`1.7fr 1fr`), backoffice con panel lateral de 340px.
    * `1440px` y `1920px`: ajustes de contenedor (`--container-xl`) y de tamaño de títulos.
    * Grilla del catálogo: **1 columna** (base y ≤480px) → **2 columnas** (≥640px) → **4 columnas** (≥1024px).
  * **CSS:** variables CSS para colores, espacios (`--space-1` a `--space-12`), radios, sombras y duraciones. **Flexbox** para navegación, botones y barras; **Grid** para catálogo, filtros, KPIs, carrito y detalle. Los estilos están separados en `base/`, `components/` y `pages/`.
  * **Accesibilidad (WCAG 2.2 AA):**
    * Enlace "Saltar al contenido principal" (`.skip-link` → `#app-main`) en todas las vistas.
    * `alt` descriptivo en imágenes de contenido (p. ej. `alt="Curl & Milanesa Gimnasio y Rotisería"` en `index.html`); íconos decorativos con `aria-hidden="true"`.
    * `<label for>` asociado a cada campo de formularios y filtros. Mensajes de error vinculados con `aria-describedby` y mostrados con `hidden` hasta el error.
    * Estados de foco con `:focus-visible` (`outline: 2px solid var(--color-focus)`).
    * `prefers-reduced-motion: reduce` desactiva animaciones (skeletons, modal, botones en carga, reveal).
    * Imágenes con `width` y `height` explícitos y formato WebP con respaldo JPG.
  * **Contraste:** medido con la fórmula WCAG 2.x (script propio en Node sobre los valores de `tokens.css`). Mínimo 4,5:1 para texto normal, 3:1 para componentes de interfaz.

    | Combinación | Ratio | Resultado |
    |---|---|---|
    | Texto `#1c1917` / fondo `#faf8f5` | 16,50:1 | Cumple |
    | Texto secundario `#57534e` / fondo `#faf8f5` | 7,20:1 | Cumple |
    | Texto secundario `#57534e` / superficie `#ffffff` | 7,63:1 | Cumple |
    | Texto atenuado `#78716c` / fondo `#faf8f5` | 4,53:1 | Cumple (margen mínimo) |
    | Blanco / botón primario `#b71c1c` | 6,57:1 | Cumple |
    | Texto inverso `#fafaf9` / secundario `#1c1917` | 16,74:1 | Cumple |
    | Acento `#f59e0b` / secundario `#1c1917` | 8,14:1 | Cumple |
    | Error `#b91c1c` / fondo de error `#fee2e2` | 5,30:1 | Cumple |
    | Enlace primario `#b71c1c` / fondo `#faf8f5` | 6,20:1 | Cumple |
    | Tema oscuro: texto `#fafaf9` / fondo `#0f0d0c` | 18,56:1 | Cumple |
    | Tema oscuro: texto secundario `#d6d3d1` / superficie `#211d1a` | 11,23:1 | Cumple |
    | **Foco `#f59e0b` / fondo `#faf8f5`** | **2,03:1** | **No cumple 3:1. Pendiente.** |
    | **Primario oscuro `#dc2626` / fondo `#0f0d0c`** | **4,01:1** | **No cumple 4,5:1 para texto normal. Pendiente.** |

* **Bloqueos resueltos:**
  * **Definición del diseño al inicio:** se resolvió usando Google Stitch para el diseño base y el logo, Figma y Adobe XD existen como alternativas, pero no se usaron.
  * **Lint de CSS (243 errores de Stylelint):** los nombres BEM (`bloque__elemento--modificador`) no pasaban el preset estándar. Se ajustó `selector-class-pattern` en `frontend/.stylelintrc.json` en lugar de renombrar las clases. Además se corrigieron dos selectores duplicados, una propiedad `clip` deprecada y un orden de especificidad en `catalog.css`.
  * **Lint de JS:** tres errores de ESLint (`eqeqeq`, dos `no-empty`) y un import sin usar.
  * **Pruebas que no corrían:** `node --test` con un directorio falla en Node 25; se cambió a un patrón de archivos. Los imports de los tests apuntaban a `frontend/` desde una carpeta que estaba tres niveles más abajo.
  * **`npm start` no encontraba el servidor:** el script buscaba `scripts/servidor.mjs` dentro de `frontend/`. Ahora apunta a `../scripts/servidor.mjs`.

* **Uso y validación de IA:**
  * **Google Stitch:** generó el diseño y el logo.
  * **Imágenes:** generadas con IA: **google gemini**. Revisadas por tamaño (JPG y WebP en `frontend/assets/`), `alt` y peso.
  * **Verificación propia:**
    * `npm run lint`: **pasa** (ESLint y Stylelint sin errores).
    * `npm run format:check`: **pasa** (Prettier; se aplicó `npm run format` a 16 archivos).
    * `npm test`: **29 de 29 pruebas pasan**, 0 fallas.
    * `npm start`: el servidor responde `/` y `/src/views/errores/404.html` con 200, y una ruta inexistente con 404.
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
