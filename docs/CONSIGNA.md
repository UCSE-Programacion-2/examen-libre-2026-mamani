# Consigna Oficial — Proyecto Integrador de Examen Libre (2026)

* **Asignatura:** Programación II — Ingeniería Informática (UCSE, Jujuy)
* **Estudiante:** Gonzalo Mamani
* **Proyecto Asignado:** **Curl & Milanesa** (*Gimnasio & Rotisería de Minutas*)
* **Token de Autoría:** `LIBRE2026-MAMANI-CM`
* **Cierre de Código (`main`):** **15/12/2026 23:59 (hora Argentina)**
* **Cierre de Video Demo (Issue #22):** **16/12/2026 23:59 (hora Argentina)**
* **Mesa de Examen Presencial:** **17/12/2026 18:30 (presencial)**

---

## 1. Propósito del Examen Libre y Alcance

Conforme a la Planificación de Cátedra 2026 (Sección 10.3 — Examen Final Libre), la acreditación de la materia consta de **tres instancias complementarias**:

1. **Trabajo de Campo (Pre-requisito habilitante — este repositorio):** Desarrollo individual de las **Etapas 1, 2 y 3** del Proyecto Integrador (Unidades 1 a 6: Maquetado HTML5/CSS3 + Backend Node/Express/MongoDB/JWT + Integración en JavaScript Vanilla).
2. **Instancia Práctica Presencial (17/12/2026 18:30 (presencial)):** Resolución en vivo (*Live Coding*) de un examen práctico de **React (Unidades 7 y 8)**.
3. **Instancia Teórica y Defensa Presencial (17/12/2026 18:30 (presencial)):** Evaluación conceptual del programa completo y **defensa oral individual** del código entregado en este repositorio.

> 🚫 **Restricción clave:** Este repositorio debe desarrollarse **sin React** (ni Vue, Angular, Next.js o similares). El frontend de la Etapa 3 debe estar escrito en **JavaScript Vanilla (ES6+ modular)**.

---

## 2. Descripción del Dominio Híbrido: Curl & Milanesa

Un local híbrido en Jujuy donde entrenás pesado y te llevás (o pedís online) minutas proteicas, viandas fitness, milanesas XL y pases/accesorios del gimnasio.

### 2.1. Categorías y Catálogo Mínimo
Debés diseñar y cargar al menos **12 productos** reales/verosímiles distribuidos de forma equilibrada entre **ambos rubros** (`gimnasio` y `rotiseria`) y las **3 categorías** obligatorias:

1. **Minutas & Rotisería** (`minutas-rotiseria`): Milanesa Napolitana Proteica · Sándwich de Suprema Post-Entreno · Milanesa a Caballo XL · Papas al Horno Especiadas
1. **Viandas Fitness** (`viandas-fitness`): Bowl Pollo + Arroz Integral · Tortilla de Avena y Claras · Pechuga Grillada + Puré de Batata · Ensalada César con Pollo Crispy
1. **Gimnasio & Accesorios** (`gimnasio-pases`): Pase Mensual Musculación · Pase Semanal Cross-Training · Botella Shaker 700ml · Straps de Levantamiento

### 2.2. Atributos Obligatorios del Modelo `Product` (Mongoose)
Además de los campos base (`name`, `price`, `category`, `description`, `image`, `timestamps`), tu esquema debe modelar y validar estos campos propios del negocio:

| Campo | Tipo / Restricción | Descripción |
| :--- | :--- | :--- |
| `rubro` | `String (enum: ['gimnasio', 'rotiseria'], required)` | Identifica si el ítem pertenece al gimnasio o a la rotisería. |
| `caloriasAprox` | `Number (min: 0, default: 0)` | Calorías aproximadas por porción (0 si es pase o accesorio de gimnasio). |
| `proteinasGramos` | `Number (min: 0, default: 0)` | Gramos de proteína estimados (0 si es pase o accesorio). |
| `porcionOTipo` | `String (required)` | Ej.: "Individual", "Para compartir", "Mensual", "Unidad". |
| `stock` | `Number (min: 0, required)` | Unidades o cupos disponibles. |

### 2.3. Filtros Obligatorios en Backend y Frontend
El endpoint `GET /api/products` y el panel de filtros de `index.html` deben soportar (de forma individual y combinada):
* `category`: filtra por categoría exacta (`minutas-rotiseria`, `viandas-fitness`, `gimnasio-pases`).
* `rubro`: filtra por `gimnasio` o `rotiseria`.
* `minProtein`: filtra ítems con `proteinasGramos >= minProtein`.
* `maxPrice`: filtra ítems con `price <= maxPrice`.

### 2.4. Regla de Negocio Obligatoria en Carrito: Combo Pump & Mila
Si el carrito contiene al menos **1 ítem del rubro `gimnasio`** y **1 ítem del rubro `rotiseria`**, aplicar automáticamente un **10% de descuento** ("Combo Pump & Mila") mostrando Subtotal, Descuento (-10%) y Total Final.

---

## 3. Reglas de Ingeniería y Trazabilidad (Condición Excluyente)

Para que el trabajo sea evaluado y aprobado como pre-requisito, rigen estrictamente estas reglas:

1. **Trabajo Incremental por Tramos (Anti One-Shot):**
   * En la pestaña **Issues** tenés **22 tareas pre-cargadas** que marcan el paso a paso del proyecto.
   * Está **prohibido hacer commits/push directos a `main`** (el hook local `pre-push` lo bloquea y GitHub Actions audita automáticamente cada push a `main`). Debés trabajar en ramas (`feat/...`, `fix/...`, `chore/...`, `docs/...`) e integrar mediante **Pull Requests** hacia `main`.
   * Como trabajás de forma individual, los PRs **no requieren revisión de compañeros**, pero **sí pasan validaciones automáticas** en GitHub Actions:
     * Mensajes de commit en formato **Conventional Commits** (`type(scope): subject`). Ver [convencional-commits.md](./convencional-commits.md).
     * Descripción del PR incluyendo `Closes #ID`, la etapa correspondiente y la sección `## Uso de IA` completada.
   * **Un único commit o un PR gigante con todo el proyecto generado de golpe invalida la trazabilidad del proceso.**
2. **Uso Ético de Inteligencia Artificial y Defensa Obligatoria:**
   * En este Trabajo de Campo podés usar herramientas de IA como soporte profesional, **declarando honestamente** qué asistió la IA y qué verificaste o corregiste en cada PR y en [DEVLOG.md](./DEVLOG.md).
   * **Cláusula de Autoría:** En la mesa del **17/12/2026 18:30 (presencial)** se te harán preguntas específicas sobre tu código y se te podrá pedir **una modificación menor en vivo sin IA**. Si no lográs explicar cómo funciona tu propia aplicación, el proyecto queda desaprobado aunque ejecute.
3. **Protección de Datos y Seguridad (Ley 25.326):**
   * **Prohibido** subir archivos `.env`, cadenas de conexión de MongoDB Atlas, `JWT_SECRET` o datos personales reales.
   * El script `npm run seed` debe crear exclusivamente usuarios ficticios con contraseñas hasheadas (`bcryptjs`).
4. **Puntualidad Estricta:**
   * **Código:** el último commit/merge en `main` debe tener timestamp igual o anterior al **15/12/2026 23:59 (hora Argentina)**. Commits posteriores no serán considerados.
   * **Video Demo (3 a 5 min):** tenés un día adicional hasta el **16/12/2026 23:59 (hora Argentina)**, publicando el link **únicamente como comentario en el Issue #22** (sin tocar código).

---

## 4. Especificación por Etapas

### Etapa 0 — Setup e Identidad (Issues #1–#2)
* Activar git hooks (`node scripts/install-git-hooks.mjs`), verificar linters, completar `README.md` y documentar el catálogo base en `docs/catalogo-base.md`.

### Etapa 1 — Frontend Estático (Issues #3–#8 — carpeta `frontend/`)
* **5 vistas HTML5 semánticas y responsivas (Mobile First):**
  1. `index.html`: Hero + banner del **Combo Pump & Mila** + barra de filtros + grilla de catálogo.
  2. `detalle.html`: Ficha completa con atributos del dominio, selector de cantidad y estado 404.
  3. `carrito.html`: Carrito responsivo + desglose de Subtotal / Descuento (-10%) / Total + Checkout simulado.
  4. `auth.html`: Registro e Inicio de Sesión con validación HTML5.
  5. `admin.html`: Tabla de inventario + formulario de alta/edición de productos.
* **Estilos y Calidad:** CSS3 moderno (Variables CSS, Flexbox, CSS Grid), cumplimiento básico **WCAG 2.2 Nivel AA** (contraste, `alt`, `<label for>`, `:focus-visible`) y `npm run lint` sin errores.

### Etapa 2 — Backend Core & API REST (Issues #9–#15 — carpeta `backend/`)
* **Arquitectura MVC:** `config/`, `models/`, `controllers/`, `routes/`, `middlewares/`, `scripts/seed.js`.
* **Endpoints mínimos:** ver contrato en [api-contract.md](./api-contract.md):
  * `GET /api/health`
  * `POST /api/auth/register` y `POST /api/auth/login` (`bcryptjs` + `JWT`)
  * `GET /api/products` (con filtros), `GET /api/products/:id`
  * `POST /api/products`, `PUT/PATCH /api/products/:id`, `DELETE /api/products/:id` (protegidos con `verifyToken` + `requireAdmin`)
* **Códigos HTTP semánticos:** `200`, `201`, `400`, `401`, `403`, `404`.
* **Evidencia ejecutable:** `npm run seed` idempotente + colección de pruebas en [api-tests.http](./api-tests.http).

### Etapa 3 — Integración JS Vanilla (Issues #16–#21 — `frontend/src/` + `CORS`)
* Middleware `cors` habilitado en `backend/` aceptando `Authorization`.
* Módulo centralizado `frontend/src/api/api.js` con `fetch` + `async/await`.
* Catálogo y Detalle 100% dinámicos desde MongoDB (sin datos hardcodeados), con estados *loading / empty / error*.
* Autenticación real con JWT guardado en `localStorage` y Navbar dinámico según rol (`invitado` / `user` / `admin` + *Logout*).
* Carrito persistente en `localStorage` con cálculo en vivo del **Combo Pump & Mila (-10%)**.
* Backoffice `admin.html` operativo (`POST`, `PUT/PATCH`, `DELETE` enviando `Bearer <token>`).

---

## 5. Criterios de Pre-Aprobación (Auditoría Docente del 16/12)

Para quedar habilitado/a a la mesa presencial del **17/12/2026 18:30 (presencial)**, el proyecto debe cumplir **todos** estos requisitos mínimos:

| Criterio | Condición de Aprobación |
| :--- | :--- |
| **Compilabilidad y Seed** | `npm install`, `npm run seed` y `npm run dev` levantan la API sin fallos; `npm run lint` sin errores críticos en `backend/` y `frontend/`. |
| **Integración End-to-End** | Login JWT, catálogo dinámico con filtros del dominio, detalle por `?id=`, carrito persistente con **Combo Pump & Mila (-10%)** y CRUD Admin funcionando contra MongoDB. |
| **Seguridad y Ley 25.326** | Rutas Admin protegidas (`401`/`403`), contraseñas hasheadas, sin `.env` ni secretos en el historial de Git. |
| **Trazabilidad** | Evolución en ramas y PRs cerrados vinculados a los Issues, Conventional Commits y `docs/DEVLOG.md` completo. |
| **Video Demo (16/12)** | Video de 3–5 min publicado en el **Issue #22** antes del **16/12/2026 23:59 (hora Argentina)**. |
