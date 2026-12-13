import { test } from 'node:test';
import assert from 'node:assert/strict';
import { showAlertPopup } from '../../components/alert-popup.js';

function createDocument() {
  const listeners = new Map();
  const document = {
    activeElement: null,
    createElement(tag) {
      return {
        tag,
        children: [],
        attributes: {},
        listeners: {},
        textContent: '',
        setAttribute(name, value) {
          this.attributes[name] = value;
        },
        append(...children) {
          this.children.push(...children);
        },
        addEventListener(name, callback) {
          this.listeners[name] = callback;
        },
        focus() {
          document.activeElement = this;
        },
        remove() {
          document.body.children = document.body.children.filter((child) => child !== this);
        },
      };
    },
    addEventListener(name, callback) {
      listeners.set(name, callback);
    },
    removeEventListener(name, callback) {
      if (listeners.get(name) === callback) listeners.delete(name);
    },
    dispatch(event) {
      listeners.get('keydown')?.(event);
    },
  };
  document.body = document.createElement('body');
  return document;
}

for (const closeMethod of ['button', 'backdrop', 'escape']) {
  test(`alerta conserva texto y foco al cerrar con ${closeMethod}`, async () => {
    const previous = globalThis.document;
    const document = createDocument();
    globalThis.document = document;
    try {
      const opener = document.createElement('button');
      opener.focus();
      const result = showAlertPopup({ title: '<título>', message: '<mensaje>' });
      const popup = document.body.children[0];
      const [backdrop, dialog] = popup.children;
      const [icon, heading, message, button] = dialog.children;
      assert.equal(popup.attributes.role, 'dialog');
      assert.equal(popup.attributes['aria-modal'], 'true');
      assert.equal(icon.textContent, '✕');
      assert.equal(heading.textContent, '<título>');
      assert.equal(message.textContent, '<mensaje>');
      assert.equal(button.textContent, 'Entendido');
      assert.equal(document.activeElement, button);
      if (closeMethod === 'button') button.listeners.click();
      if (closeMethod === 'backdrop') backdrop.listeners.click();
      if (closeMethod === 'escape') document.dispatch({ key: 'Escape', preventDefault() {} });
      assert.equal(await result, undefined);
      assert.equal(document.body.children.length, 0);
      assert.equal(document.activeElement, opener);
    } finally {
      globalThis.document = previous;
    }
  });
}

test('alerta de éxito admite etiqueta personalizada', async () => {
  const previous = globalThis.document;
  const document = createDocument();
  globalThis.document = document;
  try {
    const result = showAlertPopup({
      title: 'Listo',
      message: 'Guardado',
      variant: 'success',
      buttonLabel: 'Cerrar',
    });
    const [, dialog] = document.body.children[0].children;
    assert.equal(dialog.children[0].textContent, '✔');
    assert.match(dialog.children[0].className, /alert-popup__icon--success/);
    assert.equal(dialog.children[3].textContent, 'Cerrar');
    dialog.children[3].listeners.click();
    await result;
  } finally {
    globalThis.document = previous;
  }
});
