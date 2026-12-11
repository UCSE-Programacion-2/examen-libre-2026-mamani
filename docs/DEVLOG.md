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
* **PRs cerrados:** `#3`
* **Estado:** API REST en **.NET 10** (capas Domain, Application, Infrastructure y API) con MongoDB. Compila sin errores ni advertencias. Hay desviaciones respecto de la consigna, declaradas abajo.
* **Decisiones de Modelado NoSQL y Seguridad (ADR-002):**
  * **Stack:** la consigna pide Node.js (`bcryptjs`, `scripts/seed.js`, MVC en `config/`, `models/`, `routes/`). Implementé la API en .NET 10. Es una desviación declarada.
  * **Colecciones e índices (MongoDB):** `users` con índice único en `Email`; `refresh_tokens` con índice único en `TokenHash` y TTL en `ExpiresAtUtc`; `orders` con índices en `CreatedAtUtc` (descendente), `Status`, `Email` y `UserId`; `products` con índices en `Rubro` y `Category`; `counters` para secuencias atómicas. Fuente: `MongoStartupInitializer.cs`.
  * **IDs de productos:** enteros secuenciales desde la colección `counters` (contador `products` inicializado en 12, por los 12 productos del catálogo base).
  * **Documento `Product`:** nombre, precio (entero), categoría, rubro, descripción, imagen, calorías, proteínas, `porcionOTipo` y stock, más `CreatedAtUtc` y `UpdatedAtUtc`.
  * **Hash de contraseñas:** BCrypt (`BCrypt.Net-Next`, work factor 12). Cumple el propósito de `bcryptjs`.
  * **JWT:** HMAC-SHA256 (HS256). Access token de 15 minutos; refresh token de 7 días. `Jwt:SigningKey` debe tener al menos 32 bytes; si no, la API no arranca.
  * **Refresh tokens:** se entregan en crudo al cliente y se guardan hasheados con SHA-256.
  * **Bloqueo de cuenta:** 5 intentos fallidos consecutivos bloquean la cuenta 60 segundos (429 `LOCKED`).
  * **Rate limit:** global de 120 solicitudes por minuto por IP; política `auth` de 10 por minuto por IP. Ambas responden 429.
  * **Errores:** un único `GlobalExceptionHandler` responde `application/problem+json` con el campo `code` (`NOT_FOUND`, `OUT_OF_STOCK`, `EMAIL_TAKEN`, `INVALID_CREDENTIALS`, `VALIDATION_ERROR`, `EMPTY_CART`, `INVALID_STATUS_TRANSITION`, `INTERNAL_ERROR`).
  * **Ley 25.326:** no hay endpoint de anonimización de usuarios. El catálogo y los datos de prueba son ficticios y las contraseñas van hasheadas. `.env`, `secrets.json` y las cadenas de conexión quedan fuera del repo (`.gitignore`).
  * **Desviaciones de contrato respecto de la consigna:**
    * `GET /api/health` no existe: el health check está en `GET /health`, fuera de `/api`.
    * Los filtros de `GET /api/products` usan nombres en español: `categoria`, `rubro`, `minProteina`, `maxPrecio` (la consigna dice `category`, `minProtein`, `maxPrice`).
    * `npm run seed` no existe: el seed corre al arrancar, con `Catalog:SeedOnStartup`, y hay un seeder de imágenes.
    * Los productos se modifican en `PUT` y `DELETE /api/admin/products/{id}`, bajo `AdminOnly` (no `verifyToken` + `requireAdmin`). El estado de pedidos usa `PATCH /api/admin/orders/{id}/status`.
    * Hay códigos adicionales a los pedidos: 409, 413, 415, 422 y 429.
* **Bloqueos resueltos:**
  * **Autenticación SCRAM contra MongoDB:** la cadena de la API no coincidía con las credenciales del contenedor. Se resolvió con `scripts/set-user-secrets.ps1`, que pide usuario y clave, codifica la URL y agrega `authSource=admin`.
  * **`UserSecretsId` faltante en una copia del proyecto:** `dotnet user-secrets` no encontraba el id. El script ejecuta `user-secrets init` si falta.
  * **Contenedor de Mongo compartido entre dos copias:** ambas usan el mismo nombre de proyecto de Compose, así que comparten contenedor y volumen. Pendiente: decidir si se recrea el volumen con `down -v`.
  * **13 advertencias CS1573 en build:** faltaban `<param>` en varios controladores. Corregidas.
  * **Excepciones de validación cortadas por el debugger de VS:** no es un error; la API responde 422 `VALIDATION_ERROR`. Para probar sin cortes, usar Ctrl+F5 o `dotnet run`.
  * **Swagger:** los 17 endpoints tienen resumen, parámetros y códigos de respuesta. Pendiente: descripciones de los campos de los DTO (CS1591 está suprimido).
* **Uso y validación de IA:**
  * **Herramienta:** Claude Code (Claude, Anthropic).
  * **Asistió en:** en el armado de los scripts .ps1 y Dockerfile - YAML.
  * **Verificación propia:** Scripts PS1 y Docker: verificados y ejecutados completos en mi entorno.

---

## Etapa 3 — Integración JS Vanilla (Issues #16–#21)
* **PRs cerrados:** `#4`
* **Decisiones de Integración Cliente-Servidor (ADR-003):**
  * **Host de la API:** `frontend/src/api/config.js` toma el host de la página (`localhost` o `127.0.0.1`) y usa el puerto `5080`. Frontend y API quedan en el mismo sitio para el navegador, así la cookie de refresh (`SameSite=Lax`) viaja y la sesión sobrevive a una recarga.
  * **Sesión:** el access token vive solo en memoria; el refresh token va en cookie `HttpOnly`. El frontend guarda únicamente el usuario (`cm_session_v3`).
  * **CORS:** orígenes `http://localhost:8080` y `http://127.0.0.1:8080` configurados en el backend.
  * **Rate limit configurable:** `RateLimiting:AuthPermitLimit` (10 por minuto en producción, 100 en Development) y `RateLimiting:GlobalPermitLimit` (120 / 1000).
  * **Combo Pump & Mila (-10%):** el backend calcula `hasCombo`, `savings` y `total`. El carrito solo muestra la fila de descuento cuando hay combo.
  * **CRUD admin:** las pantallas de inventario y ventas usan `/api/admin/*` con `requireAdmin` en el cliente. El control real está en la API (`AdminOnly`).
* **Bloqueos resueltos:**
  * **Sesión admin perdida al recargar:** la API se llamaba por `127.0.0.1` mientras la web estaba en `localhost`. Son sitios distintos para el navegador: la cookie de refresh no viajaba, el refresh fallaba, la sesión se borraba y las pantallas admin devolvían 403. Se resolvió derivando el host de la API desde la página.
  * **Fila de descuento visible sin combo:** la regla `.cart-summary__row { display: flex }` pisaba el atributo `hidden`. Se agregó `.cart-summary__row[hidden] { display: none; }`.
  * **Mongo no arrancaba con auth y replica set:** `mongod` exige `--keyFile`. El compose genera el keyfile al arrancar (permisos 400, dueño 999) y `mongo-init` se conecta con las credenciales root.
  * **Dependencias con advisories altas:** `Microsoft.Bcl.Cryptography` 10.0.2 (GHSA-jhxf-6qff-p2jg) y `AutoMapper` 14.0.0 (3 advisories). Se actualizaron a `10.0.16` y `15.1.4`. Con AutoMapper 15, `MapperConfiguration` recibe `NullLoggerFactory.Instance`.
  * **Warnings de compilación:** `CS8619` (nullabilidad en `FindOneAndUpdateInSessionAsync`) y `CS0105` (`using` duplicado). Corregidos.
  * **Script con acentos rotos:** `levantar-todo.ps1` se guardó sin BOM y Windows PowerShell 5.1 lo leía como ANSI. Se guardó con BOM UTF-8.
* **Uso y validación de IA:**
  * **Herramienta:** Claude Code (Claude, Anthropic).
  * **Asistió en:** ajustes de `levantar-todo.ps1` (BOM UTF-8 y URL base) y de `backend/docker-compose.yml` (keyfile de MongoDB y credenciales de `mongo-init`).
  * **Verificación propia:** los cambios de scripts y compose se revisaron línea por línea. El build del backend compila sin errores ni advertencias.
