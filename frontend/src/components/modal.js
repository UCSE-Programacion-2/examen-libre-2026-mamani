/** Abre una confirmación accesible sin interpretar el texto como HTML.
 * @param {Object} options - Título, mensaje, etiquetas y estilo de peligro opcionales.
 * @returns {Promise<boolean>} true al confirmar; false al cancelar.
 */
export function confirmDialog({
  title,
  message,
  confirmLabel = 'Confirmar',
  cancelLabel = 'Cancelar',
  danger = false,
}) {
  return new Promise((resolve) => {
    const opener = document.activeElement;
    const modal = document.createElement('div');
    const backdrop = document.createElement('div');
    const dialog = document.createElement('div');
    const heading = document.createElement('h2');
    const paragraph = document.createElement('p');
    const actions = document.createElement('div');
    const cancel = document.createElement('button');
    const confirm = document.createElement('button');
    const titleId = `modal-title-${Date.now()}-${Math.random().toString(36).slice(2)}`;
    modal.className = 'modal';
    modal.setAttribute('role', 'dialog');
    modal.setAttribute('aria-modal', 'true');
    modal.setAttribute('aria-labelledby', titleId);
    backdrop.className = 'modal__backdrop';
    dialog.className = 'modal__dialog';
    heading.className = 'modal__title';
    heading.id = titleId;
    heading.textContent = title;
    paragraph.className = 'modal__message';
    paragraph.textContent = message;
    actions.className = 'modal__actions';
    cancel.className = 'button button--outline';
    // type button evita enviar accidentalmente un formulario cercano.
    cancel.type = 'button';
    cancel.textContent = cancelLabel;
    confirm.className = `button ${danger ? 'button--danger-soft' : 'button--primary'}`;
    // Evitamos que la confirmación envíe un formulario por defecto.
    confirm.type = 'button';
    confirm.textContent = confirmLabel;
    actions.append(cancel, confirm);
    dialog.append(heading, paragraph, actions);
    modal.append(backdrop, dialog);
    document.body.append(modal);
    document.body.classList.add('is-modal-open');

    function close(result) {
      document.removeEventListener('keydown', onKeydown);
      modal.remove();
      if (!document.querySelector('.modal')) document.body.classList.remove('is-modal-open');
      if (opener && typeof opener.focus === 'function') opener.focus();
      resolve(result);
    }
    function onKeydown(event) {
      // Escape evita su comportamiento predeterminado y cancela.
      if (event.key === 'Escape') {
        event.preventDefault();
        close(false);
      } else if (event.key === 'Tab') {
        if (event.shiftKey && document.activeElement === cancel) {
          event.preventDefault();
          confirm.focus();
        } else if (!event.shiftKey && document.activeElement === confirm) {
          event.preventDefault();
          cancel.focus();
        }
      }
    }
    cancel.addEventListener('click', () => close(false));
    confirm.addEventListener('click', () => close(true));
    backdrop.addEventListener('click', () => close(false));
    document.addEventListener('keydown', onKeydown);
    // El foco inicial en cancelar evita seleccionar por defecto una acción peligrosa.
    cancel.focus();
  });
}
