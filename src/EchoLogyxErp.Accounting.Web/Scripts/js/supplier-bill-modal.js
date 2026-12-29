function supplierBillModalCleanup() {
    document.querySelectorAll(".modal-backdrop").forEach(function (el) {
        el.remove();
    });
    document.body.classList.remove("modal-open");
    document.body.style.removeProperty("overflow");
    document.body.style.removeProperty("padding-right");
}

function supplierBillModalHide() {
    var el = document.getElementById("supplierBillEntryModal");
    if (el && typeof bootstrap !== "undefined") {
        var inst = bootstrap.Modal.getInstance(el);
        if (inst) {
            inst.hide();
        }
    }
    supplierBillModalCleanup();
}

function supplierBillModalShow() {
    supplierBillModalCleanup();
    var el = document.getElementById("supplierBillEntryModal");
    if (el && typeof bootstrap !== "undefined") {
        bootstrap.Modal.getOrCreateInstance(el).show();
    }
}

function supplierBillModalResetValidation() {
    if (typeof Page_Validators !== "undefined") {
        for (var i = 0; i < Page_Validators.length; i++) {
            var v = Page_Validators[i];
            if (v.validationGroup === "SupplierBillEntry") {
                v.isvalid = true;
                ValidatorUpdateDisplay(v);
            }
        }
    }
}