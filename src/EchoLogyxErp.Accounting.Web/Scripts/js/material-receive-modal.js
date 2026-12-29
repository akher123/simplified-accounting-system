function materialReceiveModalCleanup() {
    document.querySelectorAll(".modal-backdrop").forEach(function (el) {
        el.remove();
    });
    document.body.classList.remove("modal-open");
    document.body.style.removeProperty("overflow");
    document.body.style.removeProperty("padding-right");
}

function materialReceiveModalHide() {
    var el = document.getElementById("materialReceiveEntryModal");
    if (el && typeof bootstrap !== "undefined") {
        var inst = bootstrap.Modal.getInstance(el);
        if (inst) {
            inst.hide();
        }
    }
    materialReceiveModalCleanup();
}

function materialReceiveModalShow() {
    materialReceiveModalCleanup();
    var el = document.getElementById("materialReceiveEntryModal");
    if (el && typeof bootstrap !== "undefined") {
        bootstrap.Modal.getOrCreateInstance(el).show();
    }
}

function materialReceiveModalResetValidation() {
    if (typeof Page_Validators !== "undefined") {
        for (var i = 0; i < Page_Validators.length; i++) {
            var v = Page_Validators[i];
            if (v.validationGroup === "MaterialReceiveEntry") {
                v.isvalid = true;
                ValidatorUpdateDisplay(v);
            }
        }
    }
}