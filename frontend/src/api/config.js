/**
 * config.js — dirección de la API de Curl & Milanesa.
 *
 * En desarrollo, el backend .NET escucha en el puerto 5080 (ver backend/README).
 * El host sale de la página para que frontend y API queden en el MISMO sitio: el navegador
 * trata "localhost" y "127.0.0.1" como sitios distintos, y la cookie de refresh (SameSite=Lax)
 * no viaja entre ellos. Con host distinto, el refresh falla, la sesión se borra y las pantallas
 * admin devuelven 403 al recargar. Node (tests) no tiene window: usa 127.0.0.1.
 * Para otro entorno, cambiar solo esta constante: el resto del frontend usa rutas relativas a esta base.
 */
const pageHost = globalThis.location?.hostname || '127.0.0.1';
export const API_BASE_URL = `http://${pageHost}:5080`;
