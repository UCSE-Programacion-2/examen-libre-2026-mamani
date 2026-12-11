# Curl & Milanesa — Gimnasio & Rotisería de Minutas
**Examen Final Libre — Programación II (UCSE, 2026)**

* **Estudiante:** Gonzalo Mamani *(completar usuario GitHub en Etapa 0)*
* **Token de Autoría:** `LIBRE2026-MAMANI-CM`
* **Repositorio Oficial:** `https://github.com/UCSE-Programacion-2/examen-libre-2026-mamani`

---

## ⏰ Fechas Inamovibles

| Hito | Fecha y Hora Límite | Modalidad |
| :--- | :--- | :--- |
| **Cierre de Código (commit/merge final en `main`)** | **15/12/2026 23:59 (hora Argentina)** | Repositorio GitHub (último timestamp válido en `main`) |
| **Entrega de Video Demo (3 a 5 min)** | **16/12/2026 23:59 (hora Argentina)** | Comentario con enlace en el **Issue #22** *(sin modificar código)* |
| **Mesa de Examen Presencial** | **17/12/2026 18:30 (presencial)** | Live Coding **React** + **Teoría** + **Defensa del Proyecto** |

> ⚠️ **Leé primero la consigna completa:** toda la especificación de las Etapas 0 a 3, criterios de pre-aprobación y dinámica de la defensa está en **[docs/CONSIGNA.md](./docs/CONSIGNA.md)**.

---

## 🏪 Dominio Asignado: Curl & Milanesa

Un local híbrido en Jujuy donde entrenás pesado y te llevás (o pedís online) minutas proteicas, viandas fitness, milanesas XL y pases/accesorios del gimnasio.

### Categorías Mínimas (3 categorías, 12+ productos combinando ambos rubros)
* **Minutas & Rotisería** (`minutas-rotiseria`): ej. Milanesa Napolitana Proteica, Sándwich de Suprema Post-Entreno, Milanesa a Caballo XL.
* **Viandas Fitness** (`viandas-fitness`): ej. Bowl Pollo + Arroz Integral, Tortilla de Avena y Claras, Pechuga Grillada + Puré de Batata.
* **Gimnasio & Accesorios** (`gimnasio-pases`): ej. Pase Mensual Musculación, Pase Semanal Cross-Training, Botella Shaker 700ml.

### Regla de Negocio Distintiva (Combo Pump & Mila)
Si el carrito contiene al menos **1 ítem del rubro `gimnasio`** y **1 ítem del rubro `rotiseria`**, aplicar automáticamente un **10% de descuento** ("Combo Pump & Mila") mostrando Subtotal, Descuento (-10%) y Total Final.

---

## 📋 Mapa de Etapas y Trazabilidad (Trabajo por Tramos)

Este repositorio incluye **22 Issues pre-cargados** en la pestaña **Issues** agrupados en 5 Milestones. Debés trabajarlos **de forma incremental** (`1 Issue = 1 Rama = 1 Pull Request` con `Closes #ID`).

| Etapa | Foco Técnico | Carpeta Principal | Issues | Cierre Sugerido |
| :--- | :--- | :--- | :---: | :---: |
| **Etapa 0** | Setup, hooks y catálogo base | Raíz + `docs/` | `#1 – #2` | `04/12/2026` |
| **Etapa 1** | Frontend Estático (HTML5, CSS3, Responsive, WCAG 2.2 AA) | `frontend/` | `#3 – #8` | `07/12/2026` |
| **Etapa 2** | Backend Core (Node, Express 5, MongoDB/Mongoose, Bcrypt, JWT) | `backend/` | `#9 – #15` | `11/12/2026` |
| **Etapa 3** | Integración JS Vanilla (`fetch`, DOM, `CORS`, Carrito + Combo, Admin) | `frontend/src/` + `backend/` | `#16 – #21` | **`15/12/2026 23:59`** |
| **Video Demo** | Video de respaldo (3–5 min) sin tocar código | **Issue #22** | `#22` | **`16/12/2026 23:59`** |

> 🚫 **Prohibido usar React u otros frameworks JS en este repositorio.** La etapa de **React (U7–U8)** se evalúa presencialmente el **17/12/2026 18:30 (presencial)**.

---

## 🚀 Cómo Ejecutar el Proyecto Localmente

*(Completar/ajustar si agregás pasos adicionales durante el desarrollo)*

### 1. Activar Git Hooks (Conventional Commits)
```bash
node scripts/install-git-hooks.mjs
```

### 2. Levantar todo con Docker (recomendado)
El backend es .NET 10 (`backend/CurlAndMilanesa.slnx`) y corre con MongoDB (replica set) y Azurite en Docker.
```powershell
# Requisitos: Docker Desktop en ejecución y backend\.env con MONGO_ROOT_USERNAME y MONGO_ROOT_PASSWORD (copiar de backend\.env.example)
powershell -ExecutionPolicy Bypass -File .\levantar-todo.ps1
# Apagar (conserva volúmenes)
powershell -ExecutionPolicy Bypass -File .\levantar-todo.ps1 -Stop
```
URLs: tienda `http://127.0.0.1:8080/`, API `http://127.0.0.1:5080/api/health`.

Usar `127.0.0.1` y no `localhost`: frontend y API deben quedar en el mismo sitio para que la cookie de refresh funcione (ver `frontend/src/api/config.js`).

### Credenciales Ficticias de Prueba (Seed — Ley 25.326)
*(Completar en Etapa 2 — Issue #15 con los usuarios ficticios generados por `npm run seed`)*
* **Admin:** `admin@curl-y-milanesa.test` / `[completar]`
* **Cliente:** `cliente@curl-y-milanesa.test` / `[completar]`

---

## 📚 Documentación Incluida en el Repositorio
* **[docs/CONSIGNA.md](./docs/CONSIGNA.md):** Enunciado completo, requisitos técnicos, reglas anti-plagio y rúbrica.
* **[docs/api-contract.md](./docs/api-contract.md):** Contrato REST recomendado para Curl & Milanesa.
* **[docs/DEVLOG.md](./docs/DEVLOG.md):** Bitácora técnica obligatoria (decisiones, bloqueos y declaración de uso de IA).
* **[docs/convencional-commits.md](./docs/convencional-commits.md):** Formato de commits exigido por el hook y GitHub Actions.
* **[docs/api-tests.http](./docs/api-tests.http):** Colección de pruebas HTTP para REST Client.
