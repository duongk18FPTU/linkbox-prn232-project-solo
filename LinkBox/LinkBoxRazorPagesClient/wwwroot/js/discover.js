(() => {
    document.querySelectorAll('[data-link-thumbnail]').forEach((image) => {
        image.addEventListener(
            'error',
            () => image.classList.add('is-unavailable'),
            { once: true });
    });

    const results = document.getElementById('discover-results');
    const skeleton = document.getElementById('discover-skeleton');
    const content = document.getElementById('discover-content');

    const showLoadingState = () => {
        results?.setAttribute('aria-busy', 'true');
        if (skeleton) {
            skeleton.hidden = false;
        }
        if (content) {
            content.hidden = true;
        }
    };

    document.getElementById('discover-filter-form')
        ?.addEventListener('submit', showLoadingState);

    document.querySelectorAll('[data-discover-page]').forEach((link) => {
        link.addEventListener('click', showLoadingState);
    });

    document.querySelectorAll('[data-discover-action]').forEach((form) => {
        form.addEventListener('submit', () => {
            const button = form.querySelector('button[type="submit"]');
            if (!button) {
                return;
            }

            button.disabled = true;
            button.setAttribute('aria-busy', 'true');
            button.textContent = button.dataset.submitLabel ?? 'Working';
        });
    });
})();
