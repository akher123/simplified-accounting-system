function voucherPostingModalCleanup() {
    document.querySelectorAll(".modal-backdrop").forEach(function (el) {
        el.remove();
    });
    document.body.classList.remove("modal-open");
    document.body.style.removeProperty("overflow");
    document.body.style.removeProperty("padding-right");
}

function voucherPostingModalHide() {
    var el = document.getElementById("voucherEntryModal");
    if (el && typeof bootstrap !== "undefined") {
        var inst = bootstrap.Modal.getInstance(el);
        if (inst) {
            inst.hide();
        }
    }
    voucherPostingModalCleanup();
}

function voucherPostingModalShow() {
    voucherPostingModalCleanup();
    var el = document.getElementById("voucherEntryModal");
    if (el && typeof bootstrap !== "undefined") {
        bootstrap.Modal.getOrCreateInstance(el).show();
    }
}

function pendingBillsModalShow() {
    var el = document.getElementById("pendingBillsModal");
    if (el && typeof bootstrap !== "undefined") {
        bootstrap.Modal.getOrCreateInstance(el).show();
    }
}

function pendingBillsModalHide() {
    var el = document.getElementById("pendingBillsModal");
    if (el && typeof bootstrap !== "undefined") {
        var inst = bootstrap.Modal.getInstance(el);
        if (inst) {
            inst.hide();
        }
    }
}

(function () {
    if (typeof Sys === "undefined" || !Sys.WebForms || !Sys.WebForms.PageRequestManager) {
        return;
    }
    var prm = Sys.WebForms.PageRequestManager.getInstance();
    prm.add_endRequest(function () {
        var entry = document.getElementById("voucherEntryModal");
        var pending = document.getElementById("pendingBillsModal");
        if ((!entry || !entry.classList.contains("show")) && (!pending || !pending.classList.contains("show"))) {
            voucherPostingModalCleanup();
        }
    });
})();