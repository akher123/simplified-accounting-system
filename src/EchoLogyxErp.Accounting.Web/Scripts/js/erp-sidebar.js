(function () {
    var storageKey = "erp-sidebar-collapsed";
    var lgMinWidth = 992;

    function isDesktop() {
        return window.matchMedia("(min-width: " + lgMinWidth + "px)").matches;
    }

    function setCollapsed(app, toggle, collapsed) {
        if (!app) {
            return;
        }

        if (collapsed) {
            app.classList.add("erp-sidebar-collapsed");
        } else {
            app.classList.remove("erp-sidebar-collapsed");
        }

        if (toggle) {
            toggle.setAttribute("aria-expanded", collapsed ? "false" : "true");
        }

        try {
            localStorage.setItem(storageKey, collapsed ? "1" : "0");
        } catch (e) {
            /* ignore */
        }
    }

    function readStoredCollapsed() {
        try {
            return localStorage.getItem(storageKey) === "1";
        } catch (e) {
            return false;
        }
    }

    function init() {
        var app = document.getElementById("erpApp");
        var toggle = document.getElementById("btnErpSidebarToggle");
        if (!app || !toggle) {
            return;
        }

        function applyForViewport() {
            if (isDesktop()) {
                setCollapsed(app, toggle, readStoredCollapsed());
            } else {
                app.classList.remove("erp-sidebar-collapsed");
                toggle.setAttribute("aria-expanded", "true");
            }
        }

        applyForViewport();

        toggle.addEventListener("click", function () {
            if (!isDesktop()) {
                return;
            }

            var collapsed = !app.classList.contains("erp-sidebar-collapsed");
            setCollapsed(app, toggle, collapsed);
        });

        var resizeTimer;
        window.addEventListener("resize", function () {
            clearTimeout(resizeTimer);
            resizeTimer = setTimeout(applyForViewport, 150);
        });
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", init);
    } else {
        init();
    }
})();