function voucherApprovalRejectModalCleanup() {
    document.querySelectorAll(".modal-backdrop").forEach(function (el) {
        el.remove();
    });
    document.body.classList.remove("modal-open");
    document.body.style.removeProperty("overflow");
    document.body.style.removeProperty("padding-right");
}

function voucherApprovalRejectModalHide() {
    var el = document.getElementById("rejectReasonModal");
    if (el && typeof bootstrap !== "undefined") {
        var inst = bootstrap.Modal.getInstance(el);
        if (inst) {
            inst.hide();
        }
    }
    voucherApprovalRejectModalCleanup();
}

function voucherApprovalRejectModalShow() {
    voucherApprovalRejectModalCleanup();
    var el = document.getElementById("rejectReasonModal");
    if (el && typeof bootstrap !== "undefined") {
        bootstrap.Modal.getOrCreateInstance(el).show();
    }
}

function voucherApprovalDetailModalShow() {
    voucherApprovalRejectModalCleanup();
    var el = document.getElementById("voucherReviewModal");
    if (el && typeof bootstrap !== "undefined") {
        bootstrap.Modal.getOrCreateInstance(el).show();
    }
}

function voucherApprovalDetailModalHide() {
    var el = document.getElementById("voucherReviewModal");
    if (el && typeof bootstrap !== "undefined") {
        var inst = bootstrap.Modal.getInstance(el);
        if (inst) {
            inst.hide();
        }
    }
    voucherApprovalRejectModalCleanup();
}

function voucherApprovalRejectModalResetValidation(summaryClientId) {
    if (typeof Page_Validators !== "undefined") {
        for (var i = 0; i < Page_Validators.length; i++) {
            var v = Page_Validators[i];
            if (v.validationGroup === "RejectReason") {
                v.isvalid = true;
                ValidatorUpdateDisplay(v);
            }
        }
    }
    if (summaryClientId) {
        var sum = document.getElementById(summaryClientId);
        if (sum) {
            sum.style.display = "none";
        }
    }
}