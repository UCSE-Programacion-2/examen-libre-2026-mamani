# API Contract — Curl & Milanesa (Gimnasio & Rotisería de Minutas)

Contrato REST base para alinear `backend/` (Etapa 2) y `frontend/` (Etapa 3). Si realizás ajustes menores en los nombres de campos, mantené este documento sincronizado.

## Base URL (Desarrollo Local)
`http://localhost:4000/api`

---

## 1. Salud del Servidor

### `GET /api/health`
* **Respuesta `200 OK`:**
```json
{
  "status": "ok",
  "service": "curl_y_milanesa",
  "token": "LIBRE2026-MAMANI-CM"
}
```

---

## 2. Autenticación (`/api/auth`)

### `POST /api/auth/register`
* **Body:**
```json
{
  "name": "Usuario Prueba",
  "email": "usuario@curl-y-milanesa.test",
  "password": "Password123!"
}
```
* **Reglas:** hashear password con `bcryptjs`, ignorar cualquier campo `role` enviado en el body (siempre crea como `user`), nunca devolver `password`.
* **Respuestas:** `201 Created`, `400 Bad Request` (validación), `409 Conflict` (email existente).

### `POST /api/auth/login`
* **Body:**
```json
{
  "email": "usuario@curl-y-milanesa.test",
  "password": "Password123!"
}
```
* **Respuesta `200 OK`:**
```json
{
  "token": "<JWT>",
  "user": {
    "id": "66f1...",
    "name": "Usuario Prueba",
    "email": "usuario@curl-y-milanesa.test",
    "role": "user"
  }
}
```
* **Error:** `401 Unauthorized` si las credenciales son inválidas.

---

## 3. Productos (`/api/products`)

### `GET /api/products` (Público)
* **Query Params obligatorios (combinables):**
* `category`: filtra por categoría exacta (`minutas-rotiseria`, `viandas-fitness`, `gimnasio-pases`).
* `rubro`: filtra por `gimnasio` o `rotiseria`.
* `minProtein`: filtra ítems con `proteinasGramos >= minProtein`.
* `maxPrice`: filtra ítems con `price <= maxPrice`.
* `page`: número de página, mayor o igual a 1 (default `1`).
* `pageSize`: ítems por página, entre 1 y 100 (default `50`).
* Si `page` o `pageSize` están fuera de rango responde `422 Unprocessable Entity` (`VALIDATION_ERROR`).
* **Ejemplo:** `GET /api/products?rubro=rotiseria&minProtein=30&maxPrice=15000`
* **Respuesta `200 OK`:**
```json
{
  "items": [
    {
      "name": "Milanesa Napolitana Proteica",
      "price": 9800,
      "category": "minutas-rotiseria",
      "rubro": "rotiseria",
      "description": "Pechuga grillada empanada en avena con salsa casera y mozzarella magra.",
      "image": "https://placehold.co/600x400?text=Milanesa+Proteica",
      "caloriasAprox": 640,
      "proteinasGramos": 52,
      "porcionOTipo": "Individual",
      "stock": 25
    }
  ]
}
```

### `GET /api/products/:id` (Público)
* **Respuestas:**
  * `200 OK` con `{ "item": { ... } }`
  * `400 Bad Request` si `:id` no es un `ObjectId` válido
  * `404 Not Found` si el producto no existe

### `POST /api/products` (Protegido: `Bearer <token>` + rol `admin`)
* **Headers:** `Authorization: Bearer <JWT_ADMIN>`
* **Body ejemplo:**
```json
{
  "name": "Milanesa Napolitana Proteica",
  "price": 9800,
  "category": "minutas-rotiseria",
  "rubro": "rotiseria",
  "description": "Pechuga grillada empanada en avena con salsa casera y mozzarella magra.",
  "image": "https://placehold.co/600x400?text=Milanesa+Proteica",
  "caloriasAprox": 640,
  "proteinasGramos": 52,
  "porcionOTipo": "Individual",
  "stock": 25
}
```
* **Respuestas:** `201 Created`, `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`.

### `PUT /api/products/:id` o `PATCH /api/products/:id` (Protegido: `admin`)
* **Respuestas:** `200 OK`, `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`.

### `DELETE /api/products/:id` (Protegido: `admin`)
* **Respuestas:** `200 OK`, `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`.

---

## 3.1 Membresías (`/api/memberships`)

### `GET /api/memberships/active` (Protegido: `Bearer <token>`)
* **Descripción:** devuelve la membresía activa del usuario autenticado con el vencimiento más lejano.
* **Regla de creación:** cada unidad de un pase de gimnasio con `porcionOTipo` `Mensual` (vence a un mes) o `Semanal` (vence a los 7 días) genera una membresía al confirmar el pedido. Los pedidos de invitados no generan membresía. Si el pedido se cancela, sus membresías pasan a `Cancelled`.
* **Respuestas:**
  * `200 OK` con el objeto `Membership` serializado: `id`, `userId`, `orderId`, `productId`, `productName`, `startsAtUtc`, `endsAtUtc`, `status`. `id` es el código que se presenta en recepción. (Pendiente: devolver un DTO sin `userId` ni `orderId`.)
  * `204 No Content` si el usuario no tiene membresía activa.
  * `401 Unauthorized` si falta el token o es inválido.

---

## 4. Formato Estándar de Errores

Todas las respuestas de error (`400`, `401`, `403`, `404`, `409`, `500`) deben respetar un formato uniforme:

```json
{
  "error": {
    "code": "BAD_REQUEST",
    "message": "Descripción clara del error para el cliente"
  }
}
```
