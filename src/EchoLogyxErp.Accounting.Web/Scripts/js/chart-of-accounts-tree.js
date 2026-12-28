(function () {
    var reservedMapCodes = ["0004", "0128", "0129", "0135"];
    window.coaLastSelectedNode = null;

    function getHidden(idSuffix) {
        var el = document.querySelector('[id$="' + idSuffix + '"]');
        return el ? el.value : "";
    }

    function setHidden(idSuffix, value) {
        var el = document.querySelector('[id$="' + idSuffix + '"]');
        if (el) {
            el.value = value || "";
        }
    }

    function readTreeJson() {
        var raw = getHidden("hfTreeJson");
        if (!raw) {
            return [];
        }
        try {
            return JSON.parse(raw);
        } catch (e) {
            return [];
        }
    }

    function filterNodes(nodes, term) {
        if (!term) {
            return nodes;
        }
        var lower = term.toLowerCase();
        var out = [];
        nodes.forEach(function (node) {
            var children = node.Items && node.Items.length ? filterNodes(node.Items, term) : [];
            var selfMatch = (node.Text || "").toLowerCase().indexOf(lower) >= 0
                || (node.Name || "").toLowerCase().indexOf(lower) >= 0;
            if (selfMatch || children.length) {
                var copy = Object.assign({}, node);
                copy.Items = children;
                copy.Expanded = true;
                out.push(copy);
            }
        });
        return out;
    }

    function renderNodes(container, nodes, depth) {
        var ul = document.createElement("ul");
        nodes.forEach(function (node) {
            var li = document.createElement("li");
            li.className = "coa-tree-node";
            li.setAttribute("data-depth", String(depth));

            var hasChildren = node.Items && node.Items.length > 0;
            if (hasChildren) {
                var toggle = document.createElement("button");
                toggle.type = "button";
                toggle.className = "coa-tree-toggle";
                toggle.setAttribute("aria-expanded", node.Expanded ? "true" : "false");
                toggle.textContent = node.Expanded ? "\u25BC" : "\u25B6";
                toggle.addEventListener("click", function (e) {
                    e.stopPropagation();
                    var expanded = toggle.getAttribute("aria-expanded") === "true";
                    toggle.setAttribute("aria-expanded", expanded ? "false" : "true");
                    toggle.textContent = expanded ? "\u25B6" : "\u25BC";
                    childWrap.style.display = expanded ? "none" : "block";
                });
                li.appendChild(toggle);
            } else {
                var spacer = document.createElement("span");
                spacer.className = "coa-tree-toggle";
                spacer.textContent = " ";
                li.appendChild(spacer);
            }

            var label = document.createElement("button");
            label.type = "button";
            label.className = "coa-tree-label";
            label.textContent = node.Text || node.Name || node.Code || "";
            label.addEventListener("click", function () {
                selectNode(node, label);
            });
            li.appendChild(label);

            var childWrap = document.createElement("div");
            if (hasChildren) {
                childWrap.style.display = node.Expanded ? "block" : "none";
                renderNodes(childWrap, node.Items, depth + 1);
                li.appendChild(childWrap);
            }

            ul.appendChild(li);
        });
        container.appendChild(ul);
    }

    function selectNode(node, labelEl) {
        document.querySelectorAll(".coa-tree-label.is-selected").forEach(function (el) {
            el.classList.remove("is-selected");
        });
        if (labelEl) {
            labelEl.classList.add("is-selected");
        }

        applySelectionToForm(node);

        var nameBox = document.querySelector('[id$="txtAccountName"]');
        if (nameBox) nameBox.value = node.Name || "";

        window.coaLastSelectedNode = node;
        updateActionButtons(node);
    }

    function applySelectionToForm(node) {
        if (!node) {
            return;
        }

        setHidden("hfRecordId", String(node.RecordId || 0));
        setHidden("hfControlCode", node.ControlCode || "");
        setHidden("hfParentCode", node.ParentCode || "");
        setHidden("hfCode", node.Code || "");
        setHidden("hfMapCode", node.MapCode || "");
        setHidden("hfHasChildMaps", node.HasChildMaps ? "1" : "0");
        setHidden("hfHasGlHeads", node.HasGlHeads ? "1" : "0");

        var parentBox = document.querySelector('[id$="txtParentCode"]');
        var codeBox = document.querySelector('[id$="txtCode"]');
        if (parentBox) {
            parentBox.value = node.ParentCode || "";
        }
        if (codeBox) {
            codeBox.value = node.Code || "";
        }
    }

    function updateActionButtons(node) {
        var control = node.ControlCode;
        var mapCode = node.MapCode || "";
        var hasChildMaps = !!node.HasChildMaps;
        var hasGlHeads = !!node.HasGlHeads;
        var reserved = reservedMapCodes.indexOf(mapCode) >= 0;

        function show(idPart, visible) {
            var btn = document.querySelector('[id$="' + idPart + '"]');
            if (btn) {
                btn.style.display = visible ? "" : "none";
            }
        }

        show("btnAddMain", control === "A");
        show("btnAddMap", control === "M");
        show("btnAddChildMap", control === "N" && !hasGlHeads && !reserved);
        show("btnAddGl", control === "N" && !hasChildMaps);
        show("btnUpdate", control === "M" || control === "N" || control === "G");
        show("btnDeleteGl", control === "G");
    }

    function paintTree(filterText) {
        var host = document.getElementById("coaTreeHost");
        if (!host) {
            return;
        }
        host.innerHTML = "";
        var data = readTreeJson();
        var visible = filterNodes(data, (filterText || "").trim());
        if (!visible.length) {
            host.innerHTML = '<p class="coa-empty">No accounts to display. Select a company or add category/class data in SQL.</p>';
            return;
        }
        var treeRoot = document.createElement("div");
        treeRoot.className = "coa-tree";
        renderNodes(treeRoot, visible, 0);
        host.appendChild(treeRoot);
    }

    function clearFormClient() {
        setHidden("hfRecordId", "0");
        setHidden("hfControlCode", "");
        setHidden("hfParentCode", "");
        setHidden("hfCode", "");
        setHidden("hfMapCode", "");
        setHidden("hfHasChildMaps", "0");
        setHidden("hfHasGlHeads", "0");
        setHidden("hfChildControlCode", "");
        window.coaLastSelectedNode = null;

        var parentBox = document.querySelector('[id$="txtParentCode"]');
        var codeBox = document.querySelector('[id$="txtCode"]');
        var nameBox = document.querySelector('[id$="txtAccountName"]');
        if (parentBox) parentBox.value = "";
        if (codeBox) codeBox.value = "";
        if (nameBox) nameBox.value = "";

        document.querySelectorAll(".coa-tree-label.is-selected").forEach(function (el) {
            el.classList.remove("is-selected");
        });

        ["btnAddMain", "btnAddMap", "btnAddChildMap", "btnAddGl", "btnUpdate", "btnDeleteGl"].forEach(function (id) {
            var btn = document.querySelector('[id$="' + id + '"]');
            if (btn) btn.style.display = "none";
        });
    }

    window.coaTreeRefresh = function () {
        var search = document.getElementById("coaTreeSearch");
        paintTree(search ? search.value : "");
    };

    window.coaTreeBindSearch = function () {
        var search = document.getElementById("coaTreeSearch");
        if (!search || search.getAttribute("data-coa-bound") === "1") {
            return;
        }
        search.setAttribute("data-coa-bound", "1");
        search.addEventListener("keyup", function () {
            paintTree(search.value);
        });
    };

    window.coaTreePrepareSave = function (childControlCode) {
        if (window.coaLastSelectedNode) {
            applySelectionToForm(window.coaLastSelectedNode);
        }
        setHidden("hfChildControlCode", childControlCode || "");
        return true;
    };

    window.coaTreeClearForm = function () {
        clearFormClient();
        return false;
    };

    document.addEventListener("DOMContentLoaded", function () {
        window.coaTreeBindSearch();
        window.coaTreeRefresh();
    });
})();