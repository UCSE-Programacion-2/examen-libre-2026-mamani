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
