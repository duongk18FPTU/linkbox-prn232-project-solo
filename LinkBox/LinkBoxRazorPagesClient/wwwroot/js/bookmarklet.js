(() => {
    const copyButton = document.getElementById("bookmarklet-copy");
    const status = document.getElementById("bookmarklet-copy-status");

    if (!copyButton || !status) {
        return;
    }

    const copyText = async (value) => {
        if (navigator.clipboard && window.isSecureContext) {
            await navigator.clipboard.writeText(value);
            return;
        }

        const textarea = document.createElement("textarea");
        textarea.value = value;
        textarea.setAttribute("readonly", "");
        textarea.style.position = "fixed";
        textarea.style.opacity = "0";
        document.body.appendChild(textarea);
        textarea.select();

        const copied = document.execCommand("copy");
        textarea.remove();

        if (!copied) {
            throw new Error("Clipboard copy failed.");
        }
    };

    copyButton.addEventListener("click", async () => {
        const bookmarklet = copyButton.dataset.bookmarklet;
        if (!bookmarklet) {
            status.textContent = "Bookmarklet code is unavailable.";
            return;
        }

        copyButton.disabled = true;
        copyButton.textContent = "Copying...";
        status.textContent = "";

        try {
            await copyText(bookmarklet);
            copyButton.textContent = "Copied";
            status.textContent = "Paste it into a bookmark URL field.";
        } catch {
            copyButton.textContent = "Copy failed";
            status.textContent = "Drag the Save to LinkBox button instead.";
        } finally {
            window.setTimeout(() => {
                copyButton.disabled = false;
                copyButton.textContent = "Copy bookmarklet code";
            }, 1800);
        }
    });
})();
