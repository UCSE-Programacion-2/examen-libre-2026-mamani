/**
 * admin-inventory.js — BACKOFFICE DE INVENTARIO (pages/admin-inventario.html).
 *
 * Responsabilidades (sólo admin):
 *   1. Listar productos en tabla (escritorio) y en tarjetas (móvil).
 *   2. Crear un producto nuevo desde el formulario.
 *   3. Editar un producto: el formulario se llena con sus datos.
 *   4. Eliminar un producto (con confirmación).
 *
 * Seguridad de la demo: sólo se ejecuta si requireAdmin() deja pasar al usuario.
 */

import { CATEGORY_LABELS, RUBRO_LABELS } from '../../api/data.js';
import { getProducts, saveProducts } from '../../api/products.js';
import { formatARS, resolveImgPath } from '../../utils/utils.js';
import { html } from '../../utils/html.js';
import { validateProduct } from '../../api/validation.js';
import { renderDataList } from '../../components/data-list.js';
import { initLayout } from '../../components/layout.js';
import { requireAdmin } from '../../api/access.js';
import { showToast } from '../../components/toast.js';
import { confirmDialog } from '../../components/modal.js';

/**
 * Inicializa la página. Se ejecuta sólo si el usuario es admin.
 * Esto evita que un cliente vea el formulario, aunque cambie la URL.
 */
function initInventoryPage() {
  initLayout({ activePage: 'admin', isSubpage: true });

  /* ── Referencias al DOM ─────────────────────────────────────────────── */
  /** Cuerpo de la tabla de escritorio. */
  const tbody = document.getElementById('inv-table-body');
  /** Contenedor de las tarjetas para móvil. */
  const cardList = document.getElementById('inv-card-list');
  /** Badge "N productos". */
  const countBadge = document.getElementById('inv-count-badge');
  /** Formulario de alta/edición. */
  const form = document.getElementById('inventory-form');

  /* ── Dibujado de la lista ───────────────────────────────────────────── */

  /**
   * Dibuja una fila de la tabla de escritorio.
   * @param {Object} p - Producto.
   * @returns {SafeHtml} Fila escapada.
   */
  function rowTemplate(p) {
    return html` <tr>
      <td>
        <img
          class="data-table__thumb"
          src="${resolveImgPath(p.image, true)}"
          alt="${p.name}"
          width="48"
          height="48"
          loading="lazy"
        />
      </td>
      <td>
        <strong>${p.name}</strong><br /><span class="u-text-secondary u-text-sm"
          >${p.porcionOTipo} · Stock: ${Number(p.stock)}</span
        >
      </td>
      <td>${RUBRO_LABELS[p.rubro] || p.rubro}</td>
      <td>${CATEGORY_LABELS[p.category] || p.category}</td>
      <td><strong>${formatARS(p.price)}</strong></td>
      <td>
        ${
          p.proteinasGramos > 0
            ? html`<span class="badge badge--accent">${Number(p.proteinasGramos)}g</span>`
            : '—'
        }
      </td>
      <td>
        <div class="data-table__actions">
          <button type="button" class="button button--outline button--sm" data-edit="${p.id}">
            Editar
          </button>
          <button type="button" class="button button--danger-soft button--sm" data-del="${p.id}">
            Eliminar
          </button>
        </div>
      </td>
    </tr>`;
  }

  /**
   * Dibuja una tarjeta para pantallas chicas (la tabla se oculta en móvil, ver tables.css).
   * @param {Object} p - Producto.
   * @returns {SafeHtml} Tarjeta escapada.
   */
  function cardTemplate(p) {
    return html` <div class="data-mobile-card">
      <div class="cart-item__top">
        <img
          class="data-table__thumb"
          src="${resolveImgPath(p.image, true)}"
          alt="${p.name}"
          width="48"
          height="48"
          loading="lazy"
        />
        <div>
          <span class="badge badge--neutral"
            >${RUBRO_LABELS[p.rubro] || p.rubro} ·
            ${CATEGORY_LABELS[p.category] || p.category}</span
          >
          <p class="cart-item__title">${p.name}</p>
        </div>
      </div>
      <div class="data-mobile-card__row">
        <strong>${formatARS(p.price)} · Stock: ${Number(p.stock)}</strong>
        <span
          >Proteínas:
          ${
            p.proteinasGramos > 0
              ? html`<span class="badge badge--accent">${Number(p.proteinasGramos)}g</span>`
              : '—'
          }</span
        >
      </div>
      <div class="data-mobile-card__actions">
        <button type="button" class="button button--outline button--sm" data-edit="${p.id}">
          Editar
        </button>
        <button type="button" class="button button--danger-soft button--sm" data-del="${p.id}">
          Eliminar
        </button>
      </div>
    </div>`;
  }

  /**
   * Redibuja la tabla, las tarjetas y el contador desde el inventario guardado.
   */
  function render() {
    const products = getProducts();
    countBadge.textContent = `${products.length} productos`;
    renderDataList({ tbody, cardList, items: products, row: rowTemplate, card: cardTemplate });
  }

  /* ── Edición: llena el formulario con los datos del producto ───────── */

  /**
   * Copia los datos de un producto a los campos del formulario y lo lleva a la vista.
   * @param {Object} p - Producto a editar.
   */
  function loadIntoForm(p) {
    document.getElementById('inv-id').value = p.id;
    document.getElementById('inv-name').value = p.name;
    document.getElementById('inv-rubro').value = p.rubro;
    document.getElementById('inv-categoria').value = p.category;
    document.getElementById('inv-price').value = p.price;
    document.getElementById('inv-protein').value = p.proteinasGramos || '';
    document.getElementById('inv-kcal').value = p.caloriasAprox || '';
    document.getElementById('inv-porcion').value = p.porcionOTipo || '';
    document.getElementById('inv-stock').value = p.stock ?? 0;
    document.getElementById('inv-image').value = p.image;
    document.getElementById('inv-desc').value = p.description;
    form.scrollIntoView({ behavior: 'smooth', block: 'start' }); // en el móvil, el formulario queda arriba
    showToast(`Editando "${p.name}"`);
  }

  /**
   * Cuando cambia el rubro, ajusta la categoría para que no quede
   * "Gimnasio y Pases" en un plato de rotisería (ni al revés).
   */
  document.getElementById('inv-rubro').addEventListener('change', (e) => {
    const categoria = document.getElementById('inv-categoria');
    if (e.target.value === 'gimnasio') categoria.value = 'gimnasio-pases';
    else if (categoria.value === 'gimnasio-pases') categoria.value = 'minutas-rotiseria';
  });

  /* ── Eventos de la lista (delegación) ───────────────────────────────── */

  /**
   * Maneja los botones Editar y Eliminar. Un listener por contenedor
   * (tabla y tarjetas) en vez de uno por botón.
   *
   * @param {MouseEvent} e - Evento de clic.
   */
  async function onListClick(e) {
    const editBtn = e.target.closest('[data-edit]');
    const delBtn = e.target.closest('[data-del]');
    const products = getProducts();

    // Editar carga el producto; eliminar requiere encontrarlo y pedir confirmación.
    if (editBtn) {
      const p = products.find((item) => item.id === Number(editBtn.dataset.edit));
      if (p) loadIntoForm(p);
    } else if (delBtn) {
      const p = products.find((item) => item.id === Number(delBtn.dataset.del));
      if (!p) return;
      if (
        !(await confirmDialog({
          title: 'Eliminar producto',
          message: `Se va a eliminar "${p.name}" del inventario. Esta acción no se puede deshacer.`,
          confirmLabel: 'Eliminar',
          danger: true,
        }))
      )
        return;
      // Volvemos a leer para no sobrescribir cambios hechos mientras el diálogo estaba abierto.
      saveProducts(getProducts().filter((item) => item.id !== p.id));
      render();
      showToast('Producto eliminado.');
    }
  }
  tbody.addEventListener('click', onListClick);
  cardList.addEventListener('click', onListClick);

  /* ── Validación y guardado ─────────────────────────────────────────── */

  /**
   * Lee el formulario y arma el objeto producto. No guarda nada: sólo arma los datos.
   * Los campos de proteína y calorías sólo aplican a Rotisería; en Gimnasio quedan en 0.
   *
   * @returns {Object} Datos del producto listos para guardar.
   */
  function readForm() {
    const rubro = document.getElementById('inv-rubro').value;
    return {
      name: document.getElementById('inv-name').value.trim(),
      rubro,
      category: document.getElementById('inv-categoria').value,
      price: Number(document.getElementById('inv-price').value),
      proteinasGramos:
        rubro === 'rotiseria' ? Number(document.getElementById('inv-protein').value || 0) : 0,
      caloriasAprox:
        rubro === 'rotiseria' ? Number(document.getElementById('inv-kcal').value || 0) : 0,
      porcionOTipo: document.getElementById('inv-porcion').value.trim() || 'Individual',
      stock: Number(document.getElementById('inv-stock').value || 10),
      image: document.getElementById('inv-image').value.trim() || 'assets/milanesa-napolitana.jpg',
      description:
        document.getElementById('inv-desc').value.trim() || 'Producto de Curl & Milanesa.',
    };
  }

  form.addEventListener('submit', async (e) => {
    // Evita la recarga nativa para validar y guardar desde JavaScript.
    e.preventDefault();
    const products = getProducts();
    const idVal = document.getElementById('inv-id').value; // vacío = alta; con valor = edición
    const payload = readForm();

    const error = validateProduct(payload);
    if (error) {
      showToast(error);
      return; // no guardamos nada si hay un error
    }

    const button = form.querySelector('[type="submit"]');
    if (button.disabled) return;
    // Deshabilita el botón para evitar duplicados.
    button.disabled = true;
    button.classList.add('button--loading');
    button.setAttribute('aria-busy', 'true');
    try {
      await new Promise((resolve) => setTimeout(resolve, 0));
      if (idVal) {
        const target = products.find((p) => p.id === Number(idVal));
        if (target) Object.assign(target, payload);
        showToast('Producto actualizado.');
      } else {
        const nextId = Math.max(0, ...products.map((p) => p.id)) + 1;
        products.push({ id: nextId, ...payload });
        showToast('Producto creado.');
      }

      saveProducts(products);
      form.reset(); // limpia los campos
      document.getElementById('inv-id').value = ''; // y deja la página en modo alta
      render();
    } finally {
      button.disabled = false;
      button.classList.remove('button--loading');
      button.setAttribute('aria-busy', 'false');
    }
  });

  document.getElementById('inv-cancel-btn')?.addEventListener('click', () => {
    form.reset();
    document.getElementById('inv-id').value = '';
  });

  render();
}

if (requireAdmin(true)) {
  initInventoryPage();
}
