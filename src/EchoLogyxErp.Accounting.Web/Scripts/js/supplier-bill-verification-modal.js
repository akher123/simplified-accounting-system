function supplierBillVerificationModalCleanup() {
    document.querySelectorAll(".modal-backdrop").forEach(function (el) {
        el.remove();
    });
    document.body.classList.remove("modal-open");
    document.body.style.removeProperty("overflow");
    document.body.style.removeProperty("padding-right");
}

function supplierBillReviewModalShow() {
    supplierBillVerificationModalCleanup();
    var el = document.getElementById("supplierBillReviewModal");
    if (el && typeof bootstrap !== "undefined") {
        bootstrap.Modal.getOrCreateInstance(el).show();
    }
}

function supplierBillReasonModalShow() {
    supplierBillVerificationModalCleanup();
    var el = document.getElementById("supplierBillReasonModal");
    if (el && typeof bootstrap !== "undefined") {
        bootstrap.Modal.getOrCreateInstance(el).show();
    }
}

function supplierBillReviewModalHide() {
    var el = document.getElementById("supplierBillReviewModal");
    if (el && typeof bootstrap !== "undefined") {
        var inst = bootstrap.Modal.getInstance(el);
        if (inst) {
            inst.hide();
        }
    }
    supplierBillVerificationModalCleanup();
}