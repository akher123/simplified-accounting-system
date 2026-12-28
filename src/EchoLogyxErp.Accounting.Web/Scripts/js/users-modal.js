function userModalCleanup() {
    document.querySelectorAll(".modal-backdrop").forEach(function (el) {
        el.remove();
    });
    document.body.classList.remove("modal-open");
    document.body.style.removeProperty("overflow");
    document.body.style.removeProperty("padding-right");
}

function userModalHide() {
    var el = document.getElementById("userModal");
    if (el && typeof bootstrap !== "undefined") {
        var inst = bootstrap.Modal.getInstance(el);
        if (inst) {
            inst.hide();
        }
    }
    userModalCleanup();
}

function userModalShow() {
    userModalCleanup();
    var el = document.getElementById("userModal");
    if (el && typeof bootstrap !== "undefined") {
        bootstrap.Modal.getOrCreateInstance(el).show();
    }
}

function userModalResetValidation(summaryClientId) {
    if (typeof Page_Validators !== "undefined") {
        for (var i = 0; i < Page_Validators.length; i++) {
            var v = Page_Validators[i];
            if (v.validationGroup === "UserModal") {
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