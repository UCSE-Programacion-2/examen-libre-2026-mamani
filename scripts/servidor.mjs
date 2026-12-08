/**
 * servidor.mjs — SERVIDOR WEB LOCAL para ver la tienda en el navegador.
 *
 * ¿Por qué hace falta?
 *   Los archivos JS usan "import" (módulos ES). Chrome y Edge NO los cargan si abrís
 *   el HTML con doble clic (protocolo file://): la página se ve sin productos.
 *   Con un servidor local, en cambio, todo funciona.
 *
 * Cómo usarlo (necesitás tener Node.js instalado, cualquier versión 18 o superior):
 *   1. Abrí una terminal en la carpeta del proyecto.
 *   2. Ejecutá:  node scripts/servidor.mjs
 *   3. Abrí en el navegador:  http://localhost:8080
 *   4. Para apagarlo: Ctrl + C en la terminal.
 *
 * No tiene dependencias: sólo usa módulos que vienen con Node.js.
 */

import http from "node:http";
import { readFile } from "node:fs/promises";
import path from "node:path";
import { fileURLToPath } from "node:url";

/** Puerto donde escucha el servidor*/
const PORT = Number(process.env.PORT) || 8080;

/** Carpeta raíz del sitio: frontend/, al lado de scripts/. */
const ROOT = path.join(
  path.dirname(fileURLToPath(import.meta.url)),
  "..",
  "frontend",
);

/**
 * Tipos de contenido (MIME) según la extensión del archivo.
 * El navegador usa este dato para saber cómo interpretar cada archivo.
 */
const MIME_TYPES = {
  ".html": "text/html; charset=utf-8",
  ".css": "text/css; charset=utf-8",
  ".js": "text/javascript; charset=utf-8",
  ".json": "application/json; charset=utf-8",
  ".png": "image/png",
  ".jpg": "image/jpeg",
  ".jpeg": "image/jpeg",
  ".webp": "image/webp",
  ".svg": "image/svg+xml",
  ".ico": "image/x-icon",
};

/**
 * Convierte la URL que pidió el navegador en una ruta de archivo del disco.
 * - "/" se convierte en "index.html".
 * - "/src/views/" se convierte en "src/views/index.html" (si existe).
 * - Se bloquean rutas que salen de la carpeta del proyecto (ej. "/../secreto.txt").
 *
 * @param {string} urlPath
 * @returns {string|null}
 */
function resolveFile(urlPath) {
  const decoded = decodeURIComponent(urlPath);
  let filePath = path.join(ROOT, decoded);

  // Seguridad: la ruta final tiene que seguir dentro de ROOT.
  const relative = path.relative(ROOT, filePath);
  if (
    relative === ".." ||
    relative.startsWith(`..${path.sep}`) ||
    path.isAbsolute(relative)
  )
    return null;

  if (decoded.endsWith("/")) filePath = path.join(filePath, "index.html");
  return filePath;
}

/** Cabeceras comunes: protegen las respuestas y evitan caché durante el desarrollo. */
const HEADERS = {
  "cache-control": "no-store",
  "x-content-type-options": "nosniff",
  "referrer-policy": "same-origin",
  "x-frame-options": "DENY",
  "permissions-policy": "camera=(), microphone=(), geolocation=()",
  "content-security-policy":
    "default-src 'self'; img-src 'self' data:; style-src 'self' https://fonts.googleapis.com; font-src 'self' https://fonts.gstatic.com; script-src 'self'; object-src 'none'; base-uri 'self'; frame-ancestors 'none'; form-action 'self'",
};

/** Atiende pedidos estáticos y registra una sola línea por cada respuesta de error. */
const server = http.createServer(async (req, res) => {
  for (const [name, value] of Object.entries(HEADERS))
    res.setHeader(name, value);
  const route = req.url || "/";

  /** Envía un error sin revelar detalles internos al navegador. */
  async function sendError(code, detail) {
    let body = code === 403 ? "Acceso denegado" : "Método no permitido";
    let type = "text/plain; charset=utf-8";

    if (code === 404 || code === 500) {
      try {
        body = await readFile(
          path.join(ROOT, "src", "views", "errores", `${code}.html`),
        );
        type = "text/html; charset=utf-8";
      } catch (error) {
        detail ||= error;
        body = code === 404 ? "Archivo no encontrado" : "Error interno";
      }
    }
    console.error(
      `${req.method} ${route} ${code}${detail ? ` ${detail.stack || detail}` : ""}`.replace(
        /[\r\n]+/g,
        " ",
      ),
    );
    res.writeHead(code, { "content-type": type });
    res.end(body);
  }

  // Rechazamos métodos que podrían sugerir operaciones distintas de servir archivos.
  if (req.method !== "GET" && req.method !== "HEAD") {
    res.setHeader("allow", "GET, HEAD");
    await sendError(405);
    return;
  }

  // Intenta las operaciones siguientes; un error pasa al manejador catch.
  try {
    const { pathname } = new URL(route, `http://localhost:${PORT}`);
    const filePath = resolveFile(pathname);
    if (!filePath) {
      await sendError(403);
      return;
    }
    const data = await readFile(filePath);
    const type =
      MIME_TYPES[path.extname(filePath).toLowerCase()] ||
      "application/octet-stream";
    res.writeHead(200, { "content-type": type });
    res.end(data);
  } catch (error) {
    const missing = ["ENOENT", "ENOTDIR", "EISDIR"].includes(error.code);
    await sendError(missing ? 404 : 500, missing ? undefined : error);
  }
});

// Comienza a escuchar en el puerto elegido y ejecuta el aviso al quedar disponible.
server.listen(PORT, () => {
  console.log(`Curl & Milanesa corriendo en http://localhost:${PORT}`);
  console.log("Para apagarlo presioná Ctrl + C.");
});
