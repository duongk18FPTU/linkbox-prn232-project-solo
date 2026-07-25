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

    document.querySelectorAll('[data-discover-page]').forEach((link) => {
        link.addEventListener('click', () => {
            results?.setAttribute('aria-busy', 'true');
            if (skeleton) {
                skeleton.hidden = false;
            }
            if (content) {
                content.hidden = true;
            }
        });
    });
})();
