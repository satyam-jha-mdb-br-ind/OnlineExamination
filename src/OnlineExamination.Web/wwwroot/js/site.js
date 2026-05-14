/**
 * EXAMPORTAL - shared UI interactions.
 * Keeps behavior generic to avoid page-specific coupling.
 */
(function () {
    "use strict";

    function setNavbarState() {
        const navbar = document.querySelector(".ep-navbar");
        if (!navbar) return;

        if (window.scrollY > 16) {
            navbar.classList.add("navbar-scrolled");
        } else {
            navbar.classList.remove("navbar-scrolled");
        }
    }

    function initPasswordToggle() {
        const toggles = document.querySelectorAll(".password-toggle");
        toggles.forEach(function (toggle) {
            toggle.addEventListener("click", function () {
                const group = toggle.closest(".input-group");
                const input = group ? group.querySelector("input") : null;
                if (!input) return;

                const icon = toggle.querySelector("i");
                const isHidden = input.type === "password";
                input.type = isHidden ? "text" : "password";

                if (icon) {
                    icon.classList.toggle("bi-eye", !isHidden);
                    icon.classList.toggle("bi-eye-slash", isHidden);
                }
                toggle.setAttribute("aria-label", isHidden ? "Hide password" : "Show password");
            });
        });
    }

    function initAutoDismissAlerts() {
        const alerts = document.querySelectorAll(".alert-dismissible");
        alerts.forEach(function (alert) {
            setTimeout(function () {
                if (typeof bootstrap !== "undefined" && bootstrap.Alert) {
                    const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
                    bsAlert.close();
                }
            }, 4500);
        });
    }

    function initTooltips() {
        if (typeof bootstrap === "undefined" || !bootstrap.Tooltip) return;
        const tooltipEls = document.querySelectorAll('[data-bs-toggle="tooltip"]');
        tooltipEls.forEach(function (el) {
            bootstrap.Tooltip.getOrCreateInstance(el);
        });
    }

    function initScrollAnimation() {
        const elements = document.querySelectorAll(".animate-on-scroll");
        if (!elements.length) return;

        if (!("IntersectionObserver" in window)) {
            elements.forEach(function (el) {
                el.classList.add("in-view");
            });
            return;
        }

        const observer = new IntersectionObserver(
            function (entries, obs) {
                entries.forEach(function (entry) {
                    if (!entry.isIntersecting) return;
                    entry.target.classList.add("in-view");
                    obs.unobserve(entry.target);
                });
            },
            { threshold: 0.12 }
        );

        elements.forEach(function (el) {
            observer.observe(el);
        });
    }

    document.addEventListener("DOMContentLoaded", function () {
        setNavbarState();
        window.addEventListener("scroll", setNavbarState, { passive: true });
        initPasswordToggle();
        initAutoDismissAlerts();
        initTooltips();
        initScrollAnimation();
    });
})();

/**
 * Used by inline onsubmit handlers in Razor views.
 * Returns a restore callback so forms can re-enable button when needed.
 */
function setBtnLoading(btnId) {
    const btn = document.getElementById(btnId);
    if (!btn) {
        return function () { };
    }

    if (btn.dataset.loading === "1") {
        return function () { };
    }

    const original = btn.innerHTML;
    btn.dataset.loading = "1";
    btn.disabled = true;
    btn.innerHTML = '<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span> Please wait...';

    return function () {
        btn.disabled = false;
        btn.dataset.loading = "0";
        btn.innerHTML = original;
    };
}
