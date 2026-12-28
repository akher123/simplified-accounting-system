function companyModalCleanup() {
    document.querySelectorAll(".modal-backdrop").forEach(function (el) {
        el.remove();
    });
    document.body.classList.remove("modal-open");
    document.body.style.removeProperty("overflow");
    document.body.style.removeProperty("padding-right");
}

function companyModalHide() {
    var el = document.getElementById("companyModal");
    if (el && typeof bootstrap !== "undefined") {
        var inst = bootstrap.Modal.getInstance(el);
        if (inst) {
            inst.hide();
        }
    }
    companyModalCleanup();
}

function companyModalShow() {
    companyModalCleanup();
    var el = document.getElementById("companyModal");
    if (el && typeof bootstrap !== "undefined") {
        bootstrap.Modal.getOrCreateInstance(el).show();
    }
}

function companyModalResetValidation(summaryClientId) {
    if (typeof Page_Validators !== "undefined") {
        for (var i = 0; i < Page_Validators.length; i++) {
            var v = Page_Validators[i];
            if (v.validationGroup === "CompanyModal") {
                v.isvalid = true;
                ValidatorUpdateDisplay(v);
            }
        }
    }
    if (summaryClientId) {
        var vs = document.getElementById(summaryClientId);
        if (vs) {
            vs.style.display = "none";
        }
    }
}