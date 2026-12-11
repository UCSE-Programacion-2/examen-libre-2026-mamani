# API Contract — Curl & Milanesa (Gimnasio & Rotisería de Minutas)

Contrato REST del backend (.NET 10, `backend/src/CurlAndMilanesa.Api`). Este documento refleja los controladores vigentes. Si cambia una ruta, un campo o un código de error, actualizalo acá en el mismo commit.

## Base URL (desarrollo local)

`http://localhost:5080/api` (perfil `http` en `backend/src/CurlAndMilanesa.Api/Properties/launchSettings.json`).

Nombres de campos en JSON: camelCase. Fechas en UTC, formato ISO 8601.

---

## 0. Convenciones

### Autenticación

* Header: `Authorization: Bearer <accessToken>`.
* El access token se obtiene en `register`, `login` o `refresh`. Dura 15 minutos y el cliente lo guarda solo en memoria.
* El refresh token nunca va en el JSON: viaja en la cookie `HttpOnly` `cm_refresh` (ver sección 2). Las peticiones desde el navegador usan `credentials: 'include'`.
* Roles: `client` (cliente) y `admin`. Los endpoints `/api/admin/*` exigen la política `AdminOnly` (rol `admin`).

### Rate limiting

* Global: 120 solicitudes por minuto por IP.
* Política `auth` (`/api/auth/*`): 10 solicitudes por minuto por IP.
* Al superar el límite responde `429 Too Many Requests`.

### Errores

Las respuestas de error usan **RFC 7807 `application/problem+json`**:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Solicitud no válida",
  "status": 422,
  "code": "VALIDATION_ERROR",
  "traceId": "0HN...",
  "errors": ["..."]
}
```

* `code`: código de negocio estable (ver tabla abajo). Es el campo que debe usar el frontend.
* `traceId`: identificador para soporte.
* `errors`: presente en validaciones. Para validación de forma (FluentValidation) es un objeto `campo → mensajes`; para reglas de dominio es un arreglo de strings.
* Campos extra según el caso: `productId` y `available` en `OUT_OF_STOCK`; `retryInSeconds` en `LOCKED`.
* En `500` el `title` es genérico y no se devuelve el detalle.

| Código | HTTP | Cuándo |
| --- | --- | --- |
| `VALIDATION_ERROR` | 422 | Datos de entrada inválidos o fuera de rango |
| `EMAIL_TAKEN` | 409 | El correo ya está registrado |
| `INVALID_CREDENTIALS` | 401 | Correo o contraseña incorrectos |
| `LOCKED` | 429 | Cuenta bloqueada tras fallos de login |
| `INVALID_REFRESH_TOKEN` | 401 | Refresh token inválido o vencido |
| `NOT_FOUND` | 404 | Recurso inexistente o que no pertenece al usuario |
| `OUT_OF_STOCK` | 409 | Falta stock de un producto |
| `EMPTY_CART` | 422 | Pedido sin líneas |
| `INVALID_STATUS_TRANSITION` | 422 | Cambio de estado de pedido no permitido |
| `IMAGE_TYPE_NOT_SUPPORTED` | 422 | Imagen que no es JPG, PNG o WEBP |
| `IMAGE_TOO_LARGE` | 422 | Imagen mayor a 2 MB |

---

## 1. Salud del servidor

### `GET /api/health` (público)

* **Respuesta `200 OK`:**
```json
{
  "status": "ok",
  "service": "curl_y_milanesa",
  "token": "LIBRE2026-MAMANI-CM"
}
```
* El `token` sale de `Health:Token` en `appsettings.json`. No es un secreto: identifica la instancia del proyecto.

### `GET /health` (sonda de infraestructura)

* Health check de ASP.NET, incluye el chequeo de MongoDB.
* `200 OK` si está sano, `503 Service Unavailable` si no. Pensado para balanceadores y Docker, no para el frontend.

### Verificación de identidad en los scripts del backend

Los scripts que levantan la API comprueban `GET /api/health` con el token configurado, no solo que el puerto responda. Así no toman por buena una API distinta que ocupe el mismo puerto.

* **Token esperado:** `Health:Token` de `backend/src/CurlAndMilanesa.Api/appsettings.json`. La variable de entorno `Health__Token` lo reemplaza, igual que dentro del contenedor.
* **Funciones:** `backend/scripts/health-identity.ps1` expone `Get-ExpectedHealthToken` y `Test-ApiIdentity`.
* **Criterio:** la verificación pasa si `/api/health` responde `status = ok` y el `token` coincide. Si no coincide, el script informa `el token no coincide: otro servicio responde en ese puerto`.

| Script | Llama a la API | Verifica el token | Motivo |
| --- | --- | --- | --- |
| `backend/scripts/start-dev-docker.ps1` | Sí (`/health` y `/api/health`) | **Sí** | Espera a que la API del stack Docker esté lista |
| `levantar-todo.ps1` (raíz) | Sí, vía `start-dev-docker.ps1` | **Sí**, vía `start-dev-docker.ps1` | Orquesta backend y frontend |
| `backend/scripts/start-dev-infra.ps1` | No | No aplica | Solo levanta Mongo y Azurite |
| `backend/scripts/validate-backend.ps1` | No | No aplica | Build, formato y estilo; no hay API corriendo |
| `backend/scripts/set-user-secrets.ps1` | No | No aplica | Carga secretos de desarrollo |

---

## 2. Autenticación (`/api/auth`)

### `POST /api/auth/register` (público, política `auth`)

* **Body:** `{ "name": "Mateo Quispe", "email": "mateo@example.com", "password": "Password123!" }`
* **Reglas:** `name` mínimo 3 caracteres; `email` válido (se guarda en minúsculas); `password` mínimo 8 y máximo 72 bytes UTF-8.
* **Respuestas:**
  * `201 Created` con `AuthResponse` (encabezado `Location: /api/auth/me`).
  * `409` `EMAIL_TAKEN`.
  * `422` `VALIDATION_ERROR`.

### `POST /api/auth/login` (público, política `auth`)

* **Body:** `{ "email": "mateo@example.com", "password": "Password123!" }`
* **Respuestas:**
  * `200 OK` con `AuthResponse`.
  * `401` `INVALID_CREDENTIALS`.
  * `429` `LOCKED` (cinco fallos bloquean 60 segundos).
  * `422` `VALIDATION_ERROR`.

**`AuthResponse`** (cuerpo):

```json
{
  "user": { "id": "66f1...", "name": "Mateo Quispe", "email": "mateo@example.com", "role": "client" },
  "accessToken": "<JWT>",
  "accessTokenExpiresAtUtc": "2026-12-10T12:15:00Z"
}
```

**Refresh token en cookie.** `register`, `login` y `refresh` agregan `Set-Cookie: cm_refresh=<opaco>; HttpOnly; SameSite=Lax; Path=/api/auth; Expires=<vencimiento>` (`Secure` fuera de `Development`). El refresh token **no viaja en el cuerpo** de las respuestas: el JavaScript no puede leerlo, lo que protege frente a XSS. El cliente debe enviar `credentials: 'include'` y el origen debe estar en `Cors:AllowedOrigins` (la API responde `Access-Control-Allow-Credentials: true`).

### `POST /api/auth/refresh` (público, política `auth`)

* **Body:** opcional. Sin cuerpo, toma el refresh token de la cookie `cm_refresh`. Con cuerpo `{ "refreshToken": "<opaco>" }` se usa ese valor (alternativa para clientes sin cookies).
* **Respuestas:** `200 OK` con `AuthResponse` nuevo y cookie rotada; `401` `INVALID_REFRESH_TOKEN` si falta, es inválido o venció; `422` `VALIDATION_ERROR`.

### `POST /api/auth/logout` (público, política `auth`)

* **Body:** opcional, igual que en `refresh`.
* **Efecto:** revoca el refresh token (cookie o cuerpo) y envía `Set-Cookie` para borrar `cm_refresh`. Si la petición trae un access token válido (`Authorization: Bearer`), también lo revoca hasta su vencimiento. Responde igual aunque no haya token.
* **Respuestas:** `204 No Content`; `422` `VALIDATION_ERROR` si el token enviado es inválido.

### `GET /api/auth/me` (`Bearer`)

* **Respuestas:**
  * `200 OK` con `{ "id", "name", "email", "role" }`.
  * `401` si falta o es inválido el token.
  * `404` `NOT_FOUND` si la cuenta ya no existe.

---

## 3. Productos públicos (`/api/products`)

### `GET /api/products`

* **Query params (opcionales, combinables):**
  * `rubro`: `gimnasio` o `rotiseria`.
  * `categoria`: `minutas-rotiseria`, `viandas-fitness` o `gimnasio-pases`.
  * `minProteina`: `proteinasGramos >= minProteina`.
  * `maxPrecio`: `price <= maxPrecio`.
  * `query`: texto libre sobre nombre y descripción.
  * `sortBy`: `id` (default), `name`, `price` o `proteinasGramos`. Otro valor responde `422` `VALIDATION_ERROR`.
  * `sortDirection`: dirección del orden.
  * `page`: mayor o igual a 1 (default `1`).
  * `pageSize`: entre 1 y 100 (default `50`).
* **Respuestas:**
  * `200 OK` con `PagedResponse<ProductResponse>`.
  * `422` `VALIDATION_ERROR` si `page` o `pageSize` están fuera de rango.

**`PagedResponse<T>`:** `{ "items": [...], "page": 1, "pageSize": 50, "totalCount": 12, "totalPages": 1 }`

**`ProductResponse`:**

```json
{
  "id": 1,
  "name": "Milanesa Napolitana Proteica",
  "price": 9800,
  "category": "minutas-rotiseria",
  "rubro": "rotiseria",
  "description": "Pechuga grillada empanada en avena con salsa casera y mozzarella magra.",
  "imageUrl": "/assets/products/milanesa-napolitana.jpg",
  "caloriasAprox": 640,
  "proteinasGramos": 52,
  "porcionOTipo": "Individual",
  "stock": 25
}
```

### `GET /api/products/{id}`

* `{id}` es entero.
* **Respuestas:** `200 OK` con `ProductResponse`; `404` `NOT_FOUND`.

---

## 4. Pedidos (`/api/orders`)

### `POST /api/orders` (anónimo o `Bearer`)

* **Body:**

```json
{
  "items": [ { "productId": 1, "quantity": 2 } ],
  "customerName": "Invitado Prueba",
  "customerEmail": "invitado@example.com"
}
```

* **Reglas:**
  * Con sesión, el nombre y el correo salen del token; `customerName` y `customerEmail` se ignoran.
  * Sin sesión, `customerName` y `customerEmail` son obligatorios.
  * El precio se toma del catálogo al confirmar. El cliente no envía precios.
  * Atómico: el descuento de stock, el pedido y las membresías se confirman juntos. Si cualquier paso falla, no queda stock descontado ni pedido a medias.
  * Si el pedido tiene pases mensuales o semanales de gimnasio y hay sesión, se generan membresías (ver sección 7).
* **Respuestas:**
  * `201 Created` con `OrderResponse` y `Location`.
  * `404` `NOT_FOUND` si algún producto no existe.
  * `409` `OUT_OF_STOCK` con `productId` y `available`.
  * `422` `VALIDATION_ERROR` o `EMPTY_CART`.

### `GET /api/orders` (`Bearer`)

* **Query params:** `page` (default `1`), `pageSize` (default `50`).
* **Respuestas:** `200 OK` con `PagedResponse<OrderResponse>` de los pedidos del usuario; `401`; `422` `VALIDATION_ERROR` si `page` o `pageSize` están fuera de rango.

### `GET /api/orders/{id}` (`Bearer`)

* **Respuestas:** `200 OK` con `OrderResponse`; `401`; `404` `NOT_FOUND` si no existe o no pertenece al usuario. Un admin puede consultar cualquier pedido.

**`OrderResponse`:**

```json
{
  "id": "CM-2049",
  "customer": "Mateo Quispe",
  "email": "mateo@example.com",
  "items": [ { "productId": 1, "name": "Milanesa Napolitana Proteica", "qty": 2, "price": 9800 } ],
  "subtotal": 19600,
  "savings": 0,
  "total": 19600,
  "hasCombo": false,
  "status": "PREPARING",
  "createdAtUtc": "2026-12-10T12:00:00Z",
  "totalItems": 2
}
```

* Los IDs de pedido son `CM-<n>`. El contador `orders` arranca en `0`, así que el primer pedido es `CM-1`.
* `status` toma los valores `PREPARING`, `READY`, `PICKED_UP`, `CANCELLED`.

---

## 5. Membresías (`/api/memberships`)

### `GET /api/memberships/active` (`Bearer`)

* **Descripción:** devuelve la membresía activa del usuario con el vencimiento más lejano.
* **Creación:** cada unidad de un pase de gimnasio con `porcionOTipo` `Mensual` (vence a un mes calendario) o `Semanal` (vence a los 7 días) crea una membresía al confirmar el pedido. Los pedidos de invitados no generan membresías.
* **Cancelación:** si el pedido pasa a `CANCELLED`, sus membresías pasan a `Cancelled` y dejan de aparecer.
* **Respuestas:**
  * `200 OK` con `{ "id", "productName", "startsAtUtc", "endsAtUtc" }`. `id` es el código que se presenta en recepción. No incluye `userId` ni `orderId`.
  * `204 No Content` si no hay membresía activa.
  * `401` si falta o es inválido el token.

---

## 6. Administración (`/api/admin/*`, rol `admin`)

Todos responden `401` sin token y `403` si la cuenta no es admin.

### Productos

| Método y ruta | Descripción | Respuestas |
| --- | --- | --- |
| `GET /api/admin/products` | Lista con filtros `rubro`, `categoria`, `minProteina`, `maxPrecio`, `q` (texto), `sortBy`, `sortDirection`, `page`, `pageSize` (distinto de `GET /api/products`, que usa `query`) | `200` `PagedResponse<ProductResponse>`; `422` |
| `POST /api/admin/products` | Crea un producto | `201` con `Location`; `422` |
| `PUT /api/admin/products/{id}` | Actualiza un producto | `200`; `404`; `422` |
| `POST /api/admin/products/{id}/image` | Sube la imagen (`multipart/form-data`, campo `file`, JPG/PNG/WEBP, máximo 2 MB) | `200` con `imageUrl`; `404`; `413`; `415`; `422` `IMAGE_TYPE_NOT_SUPPORTED` / `IMAGE_TOO_LARGE` |
| `DELETE /api/admin/products/{id}` | Elimina un producto | `204`; `404` |

**Body de `POST /api/admin/products`** (`CreateProductRequest`):

```json
{
  "name": "Milanesa Napolitana Proteica",
  "price": 9800,
  "category": "minutas-rotiseria",
  "rubro": "rotiseria",
  "description": "Pechuga grillada empanada en avena con salsa casera y mozzarella magra.",
  "image": "/assets/products/milanesa-napolitana.jpg",
  "caloriasAprox": 640,
  "proteinasGramos": 52,
  "porcionOTipo": "Individual",
  "stock": 25
}
```

* `PUT` recibe el mismo esquema, con `image` opcional (`null` mantiene la imagen actual).

### Pedidos

| Método y ruta | Descripción | Respuestas |
| --- | --- | --- |
| `GET /api/admin/orders` | Lista con filtros `query` (texto), `status` y `type` (Combo o Simple); `page` y `pageSize` | `200` `PagedResponse<OrderResponse>`; `422` `VALIDATION_ERROR` si la paginación está fuera de rango |
| `PATCH /api/admin/orders/{id}/status` | Cambia el estado. Body: `{ "status": "READY" }` | `200` con `OrderResponse`; `404`; `422` `VALIDATION_ERROR` / `INVALID_STATUS_TRANSITION` |

* Al pasar a `CANCELLED` se repone el stock de las líneas y se cancelan las membresías del pedido, en una sola transacción. Solo gana la primera transición a `CANCELLED` si hay cancelaciones concurrentes.

### Ventas

| Método y ruta | Descripción | Respuestas |
| --- | --- | --- |
| `GET /api/admin/sales/summary?limitBestsellers=4` | Indicadores del backoffice | `200` `SalesSummaryResponse` |

### Membresías

| Método y ruta | Descripción | Respuestas |
| --- | --- | --- |
| `POST /api/admin/memberships/backfill?dryRun=true` | Crea membresías de pedidos anteriores a la feature. Con `dryRun=true` (default) solo informa. Idempotente: omite pedidos que ya tienen membresías, cancelados y de invitados. Cada pedido se escribe en su propia transacción. | `200` con `MembershipBackfillResult`; `401`; `403` |

**`MembershipBackfillResult`:** `{ "dryRun": true, "ordersScanned": 120, "ordersWithMembershipsMissing": 4, "membershipsToCreate": 6, "membershipsCreated": 0 }`

**`SalesSummaryResponse`:**

```json
{
  "totalVentas": 152000,
  "cantidadPedidos": 9,
  "pendientes": 2,
  "conCombo": 3,
  "ticketPromedio": 16888.89,
  "bestsellers": [ { "productId": 1, "name": "Milanesa Napolitana Proteica", "qty": 12 } ]
}
```
