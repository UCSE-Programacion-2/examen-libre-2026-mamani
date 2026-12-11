/** Muestra una alerta accesible y restaura el foco al cerrarla. */
export function showAlertPopup({ title, message, variant = 'error', buttonLabel = 'Entendido' }) {
  return new Promise((resolve) => {
    const opener = document.activeElement;
    const popup = document.createElement('div');
    const backdrop = document.createElement('div');
    const dialog = document.createElement('div');
    const icon = document.createElement('span');
    const heading = document.createElement('h2');
    const paragraph = document.createElement('p');
    const button = document.createElement('button');
    const id = `alert-popup-${Date.now()}-${Math.random().toString(36).slice(2)}`;
    const style = variant === 'success' ? 'success' : 'error';

    popup.className = 'alert-popup__root';
    popup.setAttribute('role', 'dialog');
    popup.setAttribute('aria-modal', 'true');
    popup.setAttribute('aria-labelledby', `${id}-title`);
    popup.setAttribute('aria-describedby', `${id}-message`);
    backdrop.className = 'alert-popup__backdrop';
    dialog.className = 'alert-popup__dialog';
    icon.className = `alert-popup__icon alert-popup__icon--${style}`;
    icon.setAttribute('aria-hidden', 'true');
    icon.textContent = style === 'success' ? '✔' : '✕';
    heading.className = 'alert-popup__title';
    heading.id = `${id}-title`;
    heading.textContent = title;
    paragraph.className = 'alert-popup__message';
    paragraph.id = `${id}-message`;
    paragraph.textContent = message;
    button.className = 'button button--primary alert-popup__button';
    button.type = 'button';
    button.textContent = buttonLabel;
    dialog.append(icon, heading, paragraph, button);
    popup.append(backdrop, dialog);
    document.body.append(popup);

    function close() {
      document.removeEventListener('keydown', onKeydown);
      popup.remove();
      if (opener && typeof opener.focus === 'function') opener.focus();
      resolve();
    }
    function onKeydown(event) {
      if (event.key === 'Escape') {
        event.preventDefault();
        close();
      } else if (event.key === 'Tab') {
        event.preventDefault();
        button.focus();
      }
    }
    button.addEventListener('click', close);
    backdrop.addEventListener('click', close);
    document.addEventListener('keydown', onKeydown);
    button.focus();
  });
}
