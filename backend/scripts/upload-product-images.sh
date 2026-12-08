#!/usr/bin/env bash
# Sube las imágenes de catálogo del frontend a la API (que las guarda en Azure Blob / Azurite).
#
# Uso (credenciales solo por entorno, nunca en el repositorio):
#   API_BASE=http://127.0.0.1:5080 ADMIN_EMAIL=... ADMIN_PASSWORD=... \
#   FRONTEND_ASSETS=../MODELO/frontend/assets ./scripts/upload-product-images.sh
#
# La clave no puede contener comillas dobles porque se inserta en el JSON de login.
set -euo pipefail

: "${ADMIN_EMAIL:?Definir ADMIN_EMAIL}"
: "${ADMIN_PASSWORD:?Definir ADMIN_PASSWORD}"
API_BASE="${API_BASE:-http://127.0.0.1:5080}"
FRONTEND_ASSETS="${FRONTEND_ASSETS:-../MODELO/frontend/assets}"

# Mapa id de producto -> imagen del frontend (src/api/data.js, campo image).
declare -A IMAGES=(
  [1]=milanesa-napolitana.jpg [2]=sandwich-suprema.jpg [3]=milanesa-caballo-xl.jpg
  [4]=papas-horno.jpg [5]=bowl-pollo-arroz.jpg [6]=tortilla-avena.jpg
  [7]=pechuga-pure-batata.jpg [8]=ensalada-cesar.jpg [9]=pase-mensual.jpg
  [10]=pase-semanal.jpg [11]=botella-shaker.jpg [12]=straps-levantamiento.jpg
)

login_body="{\"email\":\"${ADMIN_EMAIL}\",\"password\":\"${ADMIN_PASSWORD}\"}"
token="$(curl -fsS -X POST "${API_BASE}/api/auth/login" -H 'Content-Type: application/json' -d "${login_body}" \
  | grep -o '"accessToken":"[^"]*"' | cut -d'"' -f4)"

if [ -z "${token}" ]; then
  echo "No se obtuvo token de administrador." >&2
  exit 1
fi

for id in $(printf '%s\n' "${!IMAGES[@]}" | sort -n); do
  file="${FRONTEND_ASSETS}/${IMAGES[$id]}"
  # curl en Git Bash necesita rutas de Windows para leer el archivo local.
  file="$(cygpath -w "$file" 2>/dev/null || echo "$file")"
  status="$(curl -sS -o /tmp/upload-$id.json -w '%{http_code}' -X POST \
    "${API_BASE}/api/admin/products/${id}/image" \
    -H "Authorization: Bearer ${token}" \
    -F "file=@${file};type=image/jpeg")"
  echo "producto ${id} (${IMAGES[$id]}): HTTP ${status}"
done
