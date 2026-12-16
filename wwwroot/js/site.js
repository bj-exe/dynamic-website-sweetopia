document.addEventListener("click", function (e) {
    var toggle = e.target.closest("[data-dropdown-toggle]");
    document.querySelectorAll(".dropdown.open").forEach(function (d) {
        if (!toggle || d !== toggle.closest(".dropdown")) d.classList.remove("open");
    });
    if (toggle) {
        toggle.closest(".dropdown").classList.toggle("open");
        return;
    }
    var nav = e.target.closest("[data-toggle-target]");
    if (nav) {
        document.querySelector(nav.getAttribute("data-toggle-target")).classList.toggle("open");
    }
    var close = e.target.closest("[data-close-flash]");
    if (close) close.parentElement.remove();
});

document.addEventListener("click", function (e) {
    var btn = e.target.closest("[data-toggle-password]");
    if (!btn) return;
    var input = btn.parentElement.querySelector("input");
    if (!input) return;
    var show = input.type === "password";
    input.type = show ? "text" : "password";
    btn.setAttribute("aria-pressed", show ? "true" : "false");
    btn.setAttribute("aria-label", show ? "Hide password" : "Show password");
    btn.classList.toggle("on", show);
});

document.addEventListener("change", function (e) {
    var input = e.target.closest("input[type=file][data-preview]");
    if (!input || !input.files || !input.files[0]) return;
    var img = document.querySelector(input.getAttribute("data-preview"));
    if (img) img.src = URL.createObjectURL(input.files[0]);
});

const loadingDelay = 160;
const loadingMessage = document.querySelector("[data-loading-message]");
const cartToast = document.querySelector("[data-cart-toast]");
const cartFeedbackEnabled = Boolean(cartToast && window.fetch);

function startButtonFeedback(button) {
    if (!button) return () => {};
    button.setAttribute("aria-disabled", "true");
    button.setAttribute("aria-busy", "true");
    const timer = setTimeout(() => button.classList.add("is-loading"), loadingDelay);
    return () => {
        clearTimeout(timer);
        button.removeAttribute("aria-disabled");
        button.removeAttribute("aria-busy");
        button.classList.remove("is-loading");
    };
}

const revealTargets = document.querySelectorAll("[data-reveal]");
if (revealTargets.length && "IntersectionObserver" in window &&
    !window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
    const observer = new IntersectionObserver((entries) => {
        for (const { isIntersecting, target } of entries) {
            if (!isIntersecting) continue;
            target.classList.replace("reveal-pending", "reveal-enter");
            observer.unobserve(target);
        }
    }, { rootMargin: "0px 0px -24px 0px" });

    requestAnimationFrame(() => {
        const belowView = Array.from(revealTargets).filter((target) =>
            target.getBoundingClientRect().top >= window.innerHeight && !target.matches(":target, :focus-within"));
        for (const target of belowView) {
            target.classList.add("reveal-pending");
            observer.observe(target);
        }
    });

    document.addEventListener("focusin", (event) => {
        const target = event.target.closest("[data-reveal]");
        if (!target) return;
        target.classList.remove("reveal-pending", "reveal-enter");
        observer.unobserve(target);
    });
}

const pageLoading = document.querySelector("[data-page-loading]");
if (pageLoading) {
    let navigationTimer;
    let pendingForm;
    let stopButtonFeedback;

    function showNavigationFeedback(message) {
        clearTimeout(navigationTimer);
        navigationTimer = setTimeout(() => {
            pageLoading.classList.add("visible");
            loadingMessage.textContent = message;
        }, loadingDelay);
    }

    document.addEventListener("click", (event) => {
        if (event.defaultPrevented || event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;

        const link = event.target.closest("a[href]");
        if (!link || link.hasAttribute("download") || (link.target && link.target !== "_self")) return;

        const destination = new URL(link.href);
        if (destination.origin !== location.origin || destination.hash || link.getAttribute("href").startsWith("#")) return;
        showNavigationFeedback("Loading page…");
    });

    document.addEventListener("submit", (event) => {
        if (event.defaultPrevented) return;

        const form = event.target;
        if (cartFeedbackEnabled && form.matches("[data-add-to-cart]")) return;
        const target = event.submitter?.getAttribute("formtarget") || form.target;
        if (target && target !== "_self") return;
        if (pendingForm) {
            event.preventDefault();
            return;
        }

        pendingForm = form;
        form.setAttribute("aria-busy", "true");
        stopButtonFeedback = startButtonFeedback(event.submitter || form.querySelector("button[type=submit]"));
        showNavigationFeedback(form.dataset.loadingLabel || "Submitting…");
    });

    window.addEventListener("pageshow", (event) => {
        if (!event.persisted) return;
        clearTimeout(navigationTimer);
        pageLoading.classList.remove("visible");
        loadingMessage.textContent = "";
        pendingForm?.removeAttribute("aria-busy");
        pendingForm = null;
        stopButtonFeedback?.();
    });
}

if (cartFeedbackEnabled) {
    const cartMessage = cartToast.querySelector("[data-cart-message]");
    const cartLink = document.querySelector("[data-cart-link]");
    const cartBadge = cartLink.querySelector("[data-cart-count]");
    let toastTimer;
    let pendingAdds = Promise.resolve();

    function showCartMessage(message, isError) {
        clearTimeout(toastTimer);
        cartMessage.textContent = message;
        cartToast.classList.toggle("error", isError);
        cartToast.classList.add("visible");
        toastTimer = setTimeout(() => {
            cartToast.classList.remove("visible");
            cartMessage.textContent = "";
        }, isError ? 5500 : 2800);
    }

    document.addEventListener("submit", function (e) {
        const form = e.target;
        if (!form.matches("[data-add-to-cart]") || e.defaultPrevented) return;

        e.preventDefault();
        const button = e.submitter || form.querySelector("button[type=submit]");
        if (button.getAttribute("aria-disabled") === "true") return;
        const body = new FormData(form);
        const stopLoading = startButtonFeedback(button);

        pendingAdds = pendingAdds.then(async () => {
            try {
                const response = await fetch(form.action, {
                    method: "POST",
                    headers: { "X-Requested-With": "XMLHttpRequest", Accept: "application/json" },
                    body
                });
                if (response.status === 401 || response.redirected) {
                    showCartMessage("Sign in again to add items to your cart.", true);
                    return;
                }
                if (!response.headers.get("Content-Type")?.includes("application/json")) throw new Error();

                const result = await response.json();
                if (Number.isInteger(result.count)) {
                    cartBadge.textContent = result.count;
                    cartBadge.hidden = result.count === 0;
                    cartLink.setAttribute("aria-label", `Cart (${result.count})`);
                }
                showCartMessage(result.message, !response.ok);
            } catch {
                showCartMessage("Couldn’t confirm the addition. Check your cart and try again.", true);
            } finally {
                stopLoading();
            }
        });
    });
}
