// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

(() => {
    const toggle = document.querySelector('[data-nav-toggle]');
    const panel = document.querySelector('[data-nav-panel]');
    if (!toggle || !panel) {
        return;
    }

    const label = toggle.querySelector('[data-nav-toggle-label]');
    const desktop = window.matchMedia('(min-width: 68.75rem)');

    const setOpen = (isOpen, returnFocus = false) => {
        toggle.setAttribute('aria-expanded', String(isOpen));
        panel.classList.toggle('is-open', isOpen);
        document.body.classList.toggle('nav-open', isOpen);
        if (label) {
            label.textContent = isOpen ? 'Close' : 'Menu';
        }

        if (returnFocus) {
            toggle.focus();
        }
    };

    toggle.addEventListener('click', () => {
        setOpen(toggle.getAttribute('aria-expanded') !== 'true');
    });

    panel.addEventListener('click', event => {
        if (event.target.closest('a, button[type="submit"]')) {
            setOpen(false);
        }
    });

    document.addEventListener('keydown', event => {
        if (event.key === 'Escape'
            && toggle.getAttribute('aria-expanded') === 'true') {
            setOpen(false, true);
        }
    });

    document.addEventListener('click', event => {
        if (toggle.getAttribute('aria-expanded') === 'true'
            && !panel.contains(event.target)
            && !toggle.contains(event.target)) {
            setOpen(false);
        }
    });

    desktop.addEventListener('change', event => {
        if (event.matches) {
            setOpen(false);
        }
    });
})();
