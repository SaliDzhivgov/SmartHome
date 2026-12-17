// Включване/изключване на устройство без презареждане (AJAX).
// Ако заявката се провали, формата се изпраща нормално, тоест функционалността никога не се губи.
(function () {
    'use strict';

    document.addEventListener('submit', async function (event) {
        const form = event.target.closest('form[data-ajax-toggle]');
        if (!form) {
            return;
        }

        event.preventDefault();

        const deviceId = form.dataset.deviceId;
        const tokenInput = form.querySelector('input[name="__RequestVerificationToken"]');
        const button = form.querySelector('button[type="submit"]');

        if (button) {
            button.disabled = true;
        }

        try {
            const response = await fetch(`/api/devices/${deviceId}/toggle`, {
                method: 'POST',
                credentials: 'same-origin',
                headers: {
                    'Accept': 'application/json',
                    'RequestVerificationToken': tokenInput ? tokenInput.value : ''
                }
            });

            if (!response.ok) {
                throw new Error('HTTP ' + response.status);
            }

            const data = await response.json();
            updateDevice(form, data.isOn);
        } catch (error) {
            form.removeAttribute('data-ajax-toggle');
            form.submit();
        } finally {
            if (button) {
                button.disabled = false;
            }
        }
    });

    function updateDevice(form, isOn) {
        const root = form.closest('[data-device-root]');
        if (root) {
            root.classList.toggle('is-on', isOn);
            root.classList.toggle('is-off', !isOn);
            root.querySelectorAll('[data-status-text]').forEach(function (element) {
                element.textContent = isOn ? 'Включено' : 'Изключено';
            });
        }

        form.querySelectorAll('[data-toggle-text]').forEach(function (element) {
            element.textContent = isOn ? 'Изключи' : 'Включи';
        });

        const button = form.querySelector('button[type="submit"]');
        if (button) {
            button.title = isOn ? 'Изключи' : 'Включи';
        }

        showMessage(isOn ? 'Устройството е включено.' : 'Устройството е изключено.');
    }

    function showMessage(text) {
        const main = document.querySelector('main');
        if (!main) {
            return;
        }

        const alert = document.createElement('div');
        alert.className = 'alert alert-success sh-alert';
        alert.setAttribute('role', 'status');
        alert.textContent = text; // textContent, а не innerHTML: защита от XSS

        main.prepend(alert);
        setTimeout(function () { alert.remove(); }, 2500);
    }
})();