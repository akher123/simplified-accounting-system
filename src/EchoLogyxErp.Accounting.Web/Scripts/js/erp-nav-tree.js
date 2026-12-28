(function () {
    var storageKey = "erp-nav-groups";

    function readStoredGroups() {
        try {
            var raw = localStorage.getItem(storageKey);
            if (!raw) {
                return null;
            }
            return JSON.parse(raw);
        } catch (e) {
            return null;
        }
    }

    function writeStoredGroups(map) {
        try {
            localStorage.setItem(storageKey, JSON.stringify(map));
        } catch (e) {
            /* ignore */
        }
    }

    function groupHasActiveLink(groupEl) {
        return !!groupEl.querySelector(".erp-nav-link.active");
    }

    function setGroupExpanded(groupEl, expanded) {
        var toggle = groupEl.querySelector(".erp-nav-group-toggle");
        if (!toggle) {
            return;
        }

        toggle.setAttribute("aria-expanded", expanded ? "true" : "false");
        if (expanded) {
            groupEl.classList.remove("erp-nav-group-collapsed");
        } else {
            groupEl.classList.add("erp-nav-group-collapsed");
        }
    }

    function applyStoredState() {
        var stored = readStoredGroups();
        if (!stored) {
            return;
        }

        document.querySelectorAll(".erp-nav-group[data-nav-group]").forEach(function (groupEl) {
            if (groupHasActiveLink(groupEl)) {
                setGroupExpanded(groupEl, true);
                return;
            }

            var id = groupEl.getAttribute("data-nav-group");
            if (!id || !Object.prototype.hasOwnProperty.call(stored, id)) {
                return;
            }

            setGroupExpanded(groupEl, !!stored[id]);
        });
    }

    function persistGroupState(groupEl) {
        var id = groupEl.getAttribute("data-nav-group");
        if (!id) {
            return;
        }

        var expanded = groupEl.querySelector(".erp-nav-group-toggle")
            .getAttribute("aria-expanded") === "true";

        var stored = readStoredGroups() || {};
        stored[id] = expanded;
        writeStoredGroups(stored);
    }

    function initNavTree(root) {
        root.querySelectorAll(".erp-nav-group-toggle").forEach(function (toggle) {
            if (toggle.getAttribute("data-erp-nav-bound") === "1") {
                return;
            }

            toggle.setAttribute("data-erp-nav-bound", "1");
            toggle.addEventListener("click", function () {
                var groupEl = toggle.closest(".erp-nav-group");
                if (!groupEl) {
                    return;
                }

                var expanded = toggle.getAttribute("aria-expanded") !== "true";
                setGroupExpanded(groupEl, expanded);
                persistGroupState(groupEl);
            });
        });
    }

    function init() {
        document.querySelectorAll(".erp-nav-wrap").forEach(function (wrap) {
            initNavTree(wrap);
        });

        applyStoredState();
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", init);
    } else {
        init();
    }
})();