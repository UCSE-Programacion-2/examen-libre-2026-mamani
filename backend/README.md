# Backend API REST — Curl & Milanesa

Esta carpeta concentra el desarrollo de **Etapa 2 (Issues #9–#15)** y el ajuste de **CORS (Issue #16)** en arquitectura en Capas desarrollada en .NET 10.

## Ejecución paso a paso (desarrollo local)

Todos los comandos se corren desde la carpeta `backend` (la que contiene `CurlAndMilanesa.slnx`).

### Requisitos

- .NET SDK 10 y Visual Studio 2026 (workload ASP.NET y desarrollo web).
- Docker Desktop iniciado (MongoDB y Azurite corren en contenedores).
- PowerShell 5.1 o superior.

### Paso 1: crear el archivo `.env`

1. Copiá `.env.example` a `.env` (en la misma carpeta `backend`).
2. Completá cada valor. `.env` está ignorado por git: no lo subas al repositorio.
3. Para `JWT_SIGNING_KEY`, generá 64 caracteres hex con `openssl rand -hex 32`, o dejá que lo genere `set-user-secrets.ps1` y copiá ese valor.

> Docker usa `.env`. La API en Visual Studio usa los user-secrets del paso 2. Son archivos distintos: mantené usuario y contraseña de MongoDB iguales en ambos.

### Paso 2: cargar los secretos de desarrollo (una sola vez por máquina)

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\set-user-secrets.ps1
```

El script:

- agrega `<UserSecretsId>` al `.csproj` si falta (`dotnet user-secrets init`);
- genera `Jwt:SigningKey` (64 caracteres hex);
- te pide `MongoDB user` y `MongoDB password` (los mismos valores `MONGO_ROOT_USERNAME` y `MONGO_ROOT_PASSWORD` de `.env`) y arma la cadena de conexión con `authSource=admin`;
- te pide `Bootstrap:AdminEmail` y `Bootstrap:AdminPassword` (confirmación de contraseña, mínimo 8 caracteres, máximo 72 bytes).

Los secretos se guardan fuera del repositorio. Cambiar `Jwt:SigningKey` invalida los tokens emitidos antes.

### Opción A: ejecutar desde Visual Studio 2026 (API en tu PC, infra en Docker)

1. Levantá MongoDB y Azurite:

   ```powershell
   powershell -ExecutionPolicy Bypass -File .\scripts\start-dev-infra.ps1
   ```

   Espera a que Mongo figure como `healthy`.
2. Abrí `CurlAndMilanesa.slnx` en Visual Studio 2026.
3. Elegí el proyecto de inicio `CurlAndMilanesa.Api` y el perfil `http`.
4. Presioná **F5**.
5. Comprobá: `http://localhost:5080/api/health` debe responder `{ "status": "ok", "service": "curl_y_milanesa", "token": "..." }` con el `Health:Token` de `appsettings.json` (o `Health__Token` si lo sobrescribís). `http://localhost:5080/health` sigue respondiendo `Healthy` (chequeo de Mongo).

Si aparece `MongoAuthenticationException` (SCRAM), las credenciales de `set-user-secrets.ps1` no coinciden con el contenedor de Mongo. Volvé a correr el paso 2 con los valores de `.env`.

### Opción B: todo en Docker (API en contenedor)

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\start-dev-docker.ps1
```

El script valida la configuración de Compose, construye y levanta `mongo`, `azurite` y `api`, y espera a que `http://localhost:8080/api/health` responda con el token de `Health:Token`. Para otro puerto: `-ApiPort 8081` (o `API_PORT` en `.env`).

En esta opción no hace falta `set-user-secrets.ps1`: la API toma los valores de `.env`.

### Detener y revisar

| Acción | Comando |
| --- | --- |
| Detener solo infra | `docker compose -f docker-compose.yml -f docker-compose.dev.yml stop mongo azurite` |
| Detener todo | `docker compose -f docker-compose.yml -f docker-compose.dev.yml down` |
| Ver logs de la API (Docker) | `docker compose -f docker-compose.yml -f docker-compose.dev.yml logs -f api` |
| Borrar datos de Mongo | `docker compose -f docker-compose.yml -f docker-compose.dev.yml down -v` (**borra la base local**) |

### Problemas frecuentes

| Síntoma | Causa | Solución |
| --- | --- | --- |
| `docker is not on PATH` o `Docker engine is not running` | Docker Desktop apagado | Iniciá Docker Desktop y esperá a que diga *running*. |
| `Missing .env` | No creaste `.env` | Paso 1. |
| `Unable to authenticate using sasl protocol mechanism SCRAM-SHA-1` | Usuario o clave de la cadena no coinciden con Mongo, o el volumen se creó con otras credenciales | Volvé a correr `set-user-secrets.ps1` con los valores de `.env`. Si el volumen es viejo, usá `down -v` (borra datos). |
| `Global property 'UserSecretsId' ... not found` | Copia del proyecto sin `UserSecretsId` | Corré `set-user-secrets.ps1` (lo agrega). |
| Docker levanta `mongo` pero la API no | Mongo no llegó a `healthy` | Revisá `docker compose ... logs mongo`. |

## Tests y validación del backend

- Tests unitarios (xUnit): `cd backend && dotnet test tests/CurlAndMilanesa.UnitTests`
- Validación de estilo y build: `powershell -ExecutionPolicy Bypass -File backend/scripts/validate-backend.ps1`
  - Sin flags corrige formato con `dotnet format` y vuelve a verificar.
  - Con `-CheckOnly` solo valida; sirve para CI.
- Reglas de estilo en `backend/.editorconfig` (2 espacios, namespaces con alcance de archivo, llaves en línea propia).
- Transacciones: el pedido (stock, orden y membresías) y la cancelación se ejecutan en una transacción de Mongo. Requiere replica set: `mongo` arranca con `--replSet rs0` y el servicio `mongo-init` lo inicializa. La cadena de conexión de la API debe incluir `replicaSet=rs0` (producción, en `.env`) o `directConnection=true` (desarrollo local).
- Tests de integración: `TEST_MONGODB_CONNECTION_STRING` apuntando a un replica set de prueba. Ejemplo: `docker run -d -p 127.0.0.1:27027:27017 mongo:8.0 --replSet rs0 --bind_ip_all` y `rs.initiate` con `localhost:27017`; luego `TEST_MONGODB_CONNECTION_STRING=mongodb://127.0.0.1:27027/?directConnection=true`.
- Gaps conocidos: los pedidos anteriores no reciben membresías retroactivamente.
