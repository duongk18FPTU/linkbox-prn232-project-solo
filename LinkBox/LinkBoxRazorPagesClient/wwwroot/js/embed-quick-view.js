(() => {
    const dialog = document.querySelector('[data-embed-dialog]');
    if (!dialog) {
        return;
    }

    const states = Array.from(dialog.querySelectorAll('[data-embed-state]'));
    const title = dialog.querySelector('[data-embed-title]');
    const player = dialog.querySelector('[data-embed-player]');
    const footer = dialog.querySelector('[data-embed-footer]');
    const originalLink = dialog.querySelector('[data-embed-original]');
    const fallback = dialog.querySelector('[data-embed-fallback]');
    const errorMessage = dialog.querySelector('[data-embed-error]');
    const unsupportedMessage = dialog.querySelector('[data-embed-unsupported]');
    const closeButton = dialog.querySelector('[data-embed-close]');
    const retryButton = dialog.querySelector('[data-embed-retry]');
    const endpoint = dialog.dataset.embedEndpoint;

    let activeRequest = null;
    let iframeTimer = null;
    let lastTrigger = null;
    let lastLinkId = null;

    const setState = (name) => {
        states.forEach((state) => {
            state.hidden = state.dataset.embedState !== name;
        });
    };

    const getSafeOriginalUrl = (value) => {
        try {
            const parsed = new URL(value);
            return parsed.protocol === 'https:' || parsed.protocol === 'http:'
                ? parsed
                : null;
        } catch {
            return null;
        }
    };

    const getSafeEmbedUrl = (value) => {
        try {
            const parsed = new URL(value);
            const isYouTube =
                parsed.origin === 'https://www.youtube-nocookie.com'
                && /^\/embed\/[A-Za-z0-9_-]{11}$/.test(parsed.pathname);
            const isTikTok =
                parsed.origin === 'https://www.tiktok.com'
                && /^\/player\/v1\/[0-9]{5,30}\/?$/.test(parsed.pathname);

            return isYouTube || isTikTok ? parsed : null;
        } catch {
            return null;
        }
    };

    const clearPlayer = () => {
        window.clearTimeout(iframeTimer);
        iframeTimer = null;
        if (!player) {
            return;
        }

        const iframe = player.querySelector('iframe');
        if (iframe) {
            iframe.src = 'about:blank';
        }
        player.replaceChildren();
    };

    const showError = (message) => {
        clearPlayer();
        if (errorMessage) {
            errorMessage.textContent = message;
        }
        setState('error');
    };

    const createPlayer = (data, embedUrl) => {
        if (!player) {
            showError('The player container is unavailable.');
            return;
        }

        const iframe = document.createElement('iframe');
        const platformName = data.platformName === 'TikTok' ? 'TikTok' : 'YouTube';
        iframe.className =
            `embed-player-frame ${platformName === 'TikTok' ? 'is-tiktok' : 'is-youtube'}`;
        iframe.title = `${platformName} player for ${data.title}`;
        iframe.loading = 'eager';
        iframe.referrerPolicy = 'strict-origin-when-cross-origin';
        iframe.allowFullscreen = true;
        iframe.setAttribute(
            'allow',
            'accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; fullscreen');
        iframe.setAttribute(
            'sandbox',
            'allow-scripts allow-same-origin allow-presentation allow-popups');

        iframe.addEventListener('load', () => {
            window.clearTimeout(iframeTimer);
            iframeTimer = null;
            setState('player');
        }, { once: true });

        iframe.addEventListener('error', () => {
            showError('The approved player could not be loaded. Open the original link instead.');
        }, { once: true });

        player.replaceChildren(iframe);
        iframe.src = embedUrl.href;
        iframeTimer = window.setTimeout(() => {
            showError('The player took too long to respond. Open the original link instead.');
        }, 15000);
    };

    const applyPreview = (data) => {
        const safeOriginal = getSafeOriginalUrl(data.originalUrl);
        if (!safeOriginal || !originalLink || !footer) {
            showError('The original link is not a safe HTTP address.');
            return;
        }

        originalLink.href = safeOriginal.href;
        footer.hidden = false;
        if (fallback) {
            fallback.textContent = data.fallbackMessage;
        }
        if (title) {
            title.textContent = data.title;
        }

        if (!data.isEmbeddable) {
            if (unsupportedMessage) {
                unsupportedMessage.textContent = data.fallbackMessage;
            }
            setState('unsupported');
            return;
        }

        const safeEmbed = getSafeEmbedUrl(data.embedUrl);
        if (!safeEmbed) {
            showError('The API returned a player outside the approved allowlist.');
            return;
        }

        createPlayer(data, safeEmbed);
    };

    const readError = async (response) => {
        try {
            const payload = await response.json();
            if (Array.isArray(payload.errors) && payload.errors.length > 0) {
                return payload.errors.join(' ');
            }
            if (typeof payload.message === 'string' && payload.message.trim()) {
                return payload.message;
            }
        } catch {
        }

        return response.status === 401
            ? 'Your session has expired. Sign in again to continue.'
            : 'We could not load this preview.';
    };

    const loadPreview = async (linkId) => {
        if (!endpoint) {
            showError('The preview endpoint is unavailable.');
            return;
        }

        activeRequest?.abort();
        clearPlayer();
        activeRequest = new AbortController();
        setState('loading');
        if (footer) {
            footer.hidden = true;
        }

        try {
            const requestUrl = new URL(endpoint, window.location.origin);
            requestUrl.searchParams.set('id', linkId);
            const response = await fetch(requestUrl, {
                method: 'GET',
                headers: { Accept: 'application/json' },
                credentials: 'same-origin',
                signal: activeRequest.signal
            });

            if (!response.ok) {
                showError(await readError(response));
                return;
            }

            const payload = await response.json();
            if (!payload?.success || !payload.data) {
                showError(payload?.message || 'The API returned an invalid preview.');
                return;
            }

            applyPreview(payload.data);
        } catch (error) {
            if (error.name !== 'AbortError') {
                showError('The preview request failed. Check the connection and try again.');
            }
        } finally {
            activeRequest = null;
        }
    };

    const openPreview = (trigger) => {
        const linkId = trigger.dataset.embedId;
        if (!/^[1-9][0-9]*$/.test(linkId || '')) {
            return;
        }

        lastTrigger = trigger;
        lastLinkId = linkId;
        if (title) {
            title.textContent = trigger.dataset.embedTitle || 'Link preview';
        }

        if (typeof dialog.showModal === 'function') {
            if (!dialog.open) {
                dialog.showModal();
            }
        } else {
            dialog.setAttribute('open', '');
        }

        closeButton?.focus();
        loadPreview(linkId);
    };

    document.querySelectorAll('[data-embed-trigger]').forEach((trigger) => {
        trigger.addEventListener('click', () => openPreview(trigger));
    });

    closeButton?.addEventListener('click', () => dialog.close());
    retryButton?.addEventListener('click', () => {
        if (lastLinkId) {
            loadPreview(lastLinkId);
        }
    });

    dialog.addEventListener('click', (event) => {
        if (event.target !== dialog) {
            return;
        }

        const bounds = dialog.getBoundingClientRect();
        const isOutside =
            event.clientX < bounds.left
            || event.clientX > bounds.right
            || event.clientY < bounds.top
            || event.clientY > bounds.bottom;
        if (isOutside) {
            dialog.close();
        }
    });

    dialog.addEventListener('close', () => {
        activeRequest?.abort();
        activeRequest = null;
        clearPlayer();
        if (footer) {
            footer.hidden = true;
        }
        lastTrigger?.focus();
    });
})();
