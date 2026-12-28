(function () {
    function parseAmount(value) {
        var n = parseFloat(String(value || "").replace(/,/g, ""));
        return isNaN(n) ? 0 : n;
    }

    function updateLineValue() {
        var debit = document.querySelector(".vp-line-debit");
        var credit = document.querySelector(".vp-line-credit");
        var rate = document.querySelector(".vp-line-rate");
        var value = document.querySelector(".vp-line-value");
        if (!debit || !credit || !rate || !value) {
            return;
        }
        var amt = Math.max(parseAmount(debit.value), parseAmount(credit.value));
        var r = parseAmount(rate.value);
        if (r <= 0) {
            r = 1;
        }
        value.value = (amt * r).toFixed(3);
    }

    function wireLineValue() {
        document.querySelectorAll(".vp-line-debit, .vp-line-credit, .vp-line-rate").forEach(function (el) {
            el.removeEventListener("input", updateLineValue);
            el.addEventListener("input", updateLineValue);
            el.removeEventListener("change", updateLineValue);
            el.addEventListener("change", updateLineValue);
        });
        updateLineValue();
    }

    if (typeof Sys !== "undefined" && Sys.WebForms && Sys.WebForms.PageRequestManager) {
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(wireLineValue);
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", wireLineValue);
    } else {
        wireLineValue();
    }
})();