/** Autenticación local de demostración; la sesión y las claves las gestionan accounts.js y session.js. */
// Estas operaciones devuelven el resultado del registro o del inicio de sesión.
import { registerUser, loginUser } from '../../api/accounts.js';
// Los validadores devuelven booleanos para impedir envíos con datos inválidos.
import { isValidEmail, isValidPassword, validateRegistration } from '../../api/validation.js';
// initLayout prepara la estructura común; sin ella no se configura la navegación.
import { initLayout } from '../../components/layout.js';
import { showAlertPopup } from '../../components/alert-popup.js';

// Configura la navegación para esta subpágina; sin esto falta su inicialización común.
initLayout({ activePage: 'auth', isSubpage: true });

/** Marca un campo según su validez; input y errorEl identifican sus elementos. */
function setFieldState(input, errorEl, valid) {
  errorEl.hidden = valid;
  input.classList.toggle('form-field__input--invalid', !valid);
  // Comunica la invalidez a lectores de pantalla.
  input.setAttribute('aria-invalid', String(!valid));
}

/** Cambia el estado del botón durante una operación; busy evita envíos duplicados. */
function setBusy(button, busy) {
  // busy indica una operación en curso; deshabilitar evita envíos duplicados.
  button.disabled = busy;
  // La clase button--loading muestra visualmente la espera.
  button.classList.toggle('button--loading', busy);
  // Informa el estado de espera a tecnologías de asistencia.
  button.setAttribute('aria-busy', String(busy));
}

/** Muestra errores generales como texto accesible; form recibe el mensaje sin HTML. */
function showError(form, message) {
  let error = form.querySelector('[data-auth-error]');
  if (!error) {
    error = document.createElement('p');
    error.dataset.authError = '';
    error.setAttribute('role', 'alert');
    form.appendChild(error);
  }
  error.textContent = message;
}

for (const id of ['login-password-error', 'reg-password-error']) {
  const error = document.getElementById(id);
  // Solo actualiza elementos existentes para evitar errores.
  if (error) error.textContent = 'La contraseña debe tener al menos 8 caracteres.';
}
const registerPassword = document.getElementById('reg-password');
if (registerPassword) registerPassword.placeholder = 'Mínimo 8 caracteres';

document.getElementById('login-form')?.addEventListener('submit', async (e) => {
  // Evita la navegación nativa para validar antes de iniciar sesión.
  e.preventDefault();
  const form = e.currentTarget;
  const button = form.querySelector('[type="submit"]');
  // Evita duplicar solicitudes mientras hay una en curso.
  if (button.disabled) return;
  const email = document.getElementById('login-email');
  const password = document.getElementById('login-password');
  const emailOk = isValidEmail(email.value);
  const passwordOk = isValidPassword(password.value);
  setFieldState(email, document.getElementById('login-email-error'), emailOk);
  setFieldState(password, document.getElementById('login-password-error'), passwordOk);
  showError(form, '');
  if (!emailOk || !passwordOk) return;
  setBusy(button, true);
  try {
    const result = await loginUser({ email: email.value.trim(), password: password.value });
    // Un rechazo muestra el motivo y evita navegar.
    if (result.error) {
      showError(
        form,
        result.error.code === 'LOCKED'
          ? `Demasiados intentos. Probá de nuevo en ${result.error.retryInSeconds} segundos.`
          : result.error.message,
      );
      return;
    }
    window.location.href =
      result.user.role === 'admin'
        ? '../admin-ventas/admin-ventas.html'
        : '../mi-cuenta/mi-cuenta.html';
  } catch (error) {
    console.error('[auth] Falló el inicio de sesión:', error);
    showError(form, 'No se pudo ingresar. Intentá nuevamente.');
  } finally {
    setBusy(button, false);
  }
});

document.getElementById('register-form')?.addEventListener('submit', async (e) => {
  // Evita la recarga nativa para validar el registro mediante JavaScript.
  e.preventDefault();
  const form = e.currentTarget;
  const button = form.querySelector('[type="submit"]');
  if (button.disabled) return;
  const name = document.getElementById('reg-name');
  const email = document.getElementById('reg-email');
  const password = document.getElementById('reg-password');
  const confirm = document.getElementById('reg-confirm');
  const errors = validateRegistration({
    name: name.value,
    email: email.value,
    password: password.value,
    confirm: confirm.value,
  });
  const checks = [
    [name, 'reg-name-error', !errors.name],
    [email, 'reg-email-error', !errors.email],
    [password, 'reg-password-error', !errors.password],
    [confirm, 'reg-confirm-error', !errors.confirm],
  ];
  checks.forEach(([input, id, valid]) => setFieldState(input, document.getElementById(id), valid));
  showError(form, '');
  if (checks.some(([, , valid]) => !valid)) return;
  setBusy(button, true);
  try {
    const result = await registerUser({
      name: name.value.trim(),
      email: email.value.trim(),
      password: password.value,
    });
    if (result.error) {
      if (result.error.code === 'EMAIL_TAKEN') {
        await showAlertPopup({
          title: 'Correo ya registrado',
          message: 'El correo ya está registrado.',
          variant: 'error',
        });
        email.focus();
      } else {
        showError(form, result.error.message);
      }
      // Evita continuar como si hubiera tenido éxito.
      return;
    }
    window.location.href = '../mi-cuenta/mi-cuenta.html';
  } catch {
    // Evita exponer detalles internos de fallos inesperados.
    showError(form, 'No se pudo registrar. Intentá nuevamente.');
  } finally {
    setBusy(button, false);
  }
});
