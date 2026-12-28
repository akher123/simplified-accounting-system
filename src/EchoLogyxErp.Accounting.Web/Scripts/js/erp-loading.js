(function () {
    var showDelayMs = 150;
    var showTimer = null;
    var bootstrapped = false;

    function showLoading() {
        var overlay = document.getElementById("erpLoadingOverlay");
        if (!overlay) {
            return;
        }

        clearTimeout(showTimer);
        showTimer = setTimeout(function () {
            document.body.classList.add("erp-loading");
            overlay.setAttribute("aria-hidden", "false");
            document.body.setAttribute("aria-busy", "true");
        }, showDelayMs);
    }

    function hideLoading() {
        clearTimeout(showTimer);
        showTimer = null;

        var overlay = document.getElementById("erpLoadingOverlay");
        document.body.classList.remove("erp-loading");
        document.body.removeAttribute("aria-busy");
        if (overlay) {
            overlay.setAttribute("aria-hidden", "true");
        }
    }

    function isInternalNavigationLink(anchor) {
        if (!anchor || anchor.tagName !== "A") {
            return false;
        }

        if (anchor.hasAttribute("download")) {
            return false;
        }

        var target = anchor.getAttribute("target");
        if (target && target.toLowerCase() === "_blank") {
            return false;
        }

        if (anchor.getAttribute("data-bs-toggle") === "dropdown") {
            return false;
        }

        var href = anchor.getAttribute("href");
        if (!href || href === "#" || href.indexOf("javascript:") === 0) {
            return false;
        }

        try {
            var url = new URL(anchor.href, window.location.href);
            if (url.origin !== window.location.origin) {
                return false;
            }

            if (
                url.pathname === window.location.pathname &&
                url.search === window.location.search &&
                url.hash
            ) {
                return false;
            }

            return true;
        } catch (e) {
            return false;
        }
    }

    function initFullPostbackLoading() {
        var form = document.querySelector("form");
        if (!form) {
            return;
        }

        form.addEventListener("submit", function () {
            if (typeof Page_IsValid !== "undefined" && !Page_IsValid) {
                return;
            }

            showLoading();
        });
    }

    function initPartialPostbackLoading() {
        if (typeof Sys === "undefined" || !Sys.WebForms || !Sys.WebForms.PageRequestManager) {
            return;
        }

        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_beginRequest(function () {
            showLoading();
        });
        prm.add_endRequest(function () {
            hideLoading();
        });
    }

    function initNavigationLoading() {
        document.addEventListener(
            "click",
            function (e) {
                if (e.defaultPrevented || e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) {
                    return;
                }

                var anchor = e.target.closest("a");
                if (!isInternalNavigationLink(anchor)) {
                    return;
                }

                showLoading();
            },
            true
        );
    }

    function init() {
        if (bootstrapped || !document.getElementById("erpLoadingOverlay")) {
            return;
        }

        bootstrapped = true;
        hideLoading();
        initPartialPostbackLoading();
        initFullPostbackLoading();
        initNavigationLoading();

        window.addEventListener("pageshow", function (event) {
            if (event.persisted) {
                hideLoading();
            }
        });
    }

    if (typeof Sys !== "undefined" && Sys.Application) {
        Sys.Application.add_load(init);
    } else if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", init);
    } else {
        init();
    }
})();