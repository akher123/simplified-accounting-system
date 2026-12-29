namespace EchoLogyxErp.Accounting.Web
{
    public partial class VoucherPosting
    {
        protected global::System.Web.UI.UpdatePanel upVoucherPosting;
        protected global::System.Web.UI.WebControls.Label lblMessage;
        protected global::System.Web.UI.WebControls.Button btnNewVoucher;
        protected global::System.Web.UI.WebControls.Label lblModalTitle;
        protected global::System.Web.UI.WebControls.Label lblModalSubtitle;
        protected global::System.Web.UI.WebControls.HiddenField hfVoucherId;
        protected global::System.Web.UI.WebControls.Panel pnlWorkflowStatus;
        protected global::System.Web.UI.WebControls.Label lblVoucherStatus;
        protected global::System.Web.UI.WebControls.Label lblRejectionReason;
        protected global::System.Web.UI.WebControls.HiddenField hfEditTempLineId;
        protected global::System.Web.UI.WebControls.HiddenField hfBillReferenceNo;
        protected global::System.Web.UI.WebControls.HiddenField hfBillDetailNo;
        protected global::System.Web.UI.WebControls.HiddenField hfBillKey;
        protected global::System.Web.UI.WebControls.DropDownList ddlCompany;
        protected global::System.Web.UI.WebControls.TextBox txtPostNo;
        protected global::System.Web.UI.WebControls.TextBox txtPostDate;
        protected global::System.Web.UI.WebControls.DropDownList ddlVoucherType;
        protected global::System.Web.UI.WebControls.TextBox txtVoucherNo;
        protected global::System.Web.UI.WebControls.Panel pnlPaymentMode;
        protected global::System.Web.UI.WebControls.DropDownList ddlPaymentMode;
        protected global::System.Web.UI.WebControls.Panel pnlCheque;
        protected global::System.Web.UI.WebControls.TextBox txtChequeNo;
        protected global::System.Web.UI.WebControls.TextBox txtChequeDate;
        protected global::System.Web.UI.WebControls.DropDownList ddlPayType;
        protected global::System.Web.UI.WebControls.TextBox txtReferenceNo;
        protected global::System.Web.UI.WebControls.TextBox txtDinNo;
        protected global::System.Web.UI.WebControls.TextBox txtAccountName;
        protected global::System.Web.UI.WebControls.DropDownList ddlAccount;
        protected global::System.Web.UI.WebControls.DropDownList ddlCostCenter;
        protected global::System.Web.UI.WebControls.DropDownList ddlCurrency;
        protected global::System.Web.UI.WebControls.TextBox txtExchangeRate;
        protected global::System.Web.UI.WebControls.Panel pnlSelectBill;
        protected global::System.Web.UI.WebControls.Button btnLoadPendingBills;
        protected global::System.Web.UI.WebControls.Panel pnlBillPaymentFields;
        protected global::System.Web.UI.WebControls.TextBox txtBillNo;
        protected global::System.Web.UI.WebControls.Panel pnlBillNoManual;
        protected global::System.Web.UI.WebControls.TextBox txtBillNoManual;
        protected global::System.Web.UI.WebControls.Panel pnlBillAmount;
        protected global::System.Web.UI.WebControls.TextBox txtBillAmount;
        protected global::System.Web.UI.WebControls.TextBox txtDebit;
        protected global::System.Web.UI.WebControls.TextBox txtCredit;
        protected global::System.Web.UI.WebControls.TextBox txtLineValue;
        protected global::System.Web.UI.WebControls.TextBox txtLineDescription;
        protected global::System.Web.UI.WebControls.Panel pnlBillFields;
        protected global::System.Web.UI.WebControls.Button btnAddLine;
        protected global::System.Web.UI.WebControls.Button btnCancelLineEdit;
        protected global::System.Web.UI.WebControls.GridView gvTempLines;
        protected global::System.Web.UI.WebControls.TextBox txtDescription;
        protected global::System.Web.UI.WebControls.Label lblDebitTotal;
        protected global::System.Web.UI.WebControls.Label lblCreditTotal;
        protected global::System.Web.UI.WebControls.Label lblBalanceStatus;
        protected global::System.Web.UI.WebControls.Button btnNew;
        protected global::System.Web.UI.WebControls.Button btnDeleteVoucher;
        protected global::System.Web.UI.WebControls.Button btnSaveVoucher;
        protected global::System.Web.UI.WebControls.Button btnClosePending;
        protected global::System.Web.UI.WebControls.GridView gvPendingBills;
        protected global::System.Web.UI.WebControls.TextBox txtSearchPostNo;
        protected global::System.Web.UI.WebControls.TextBox txtSearchVoucherNo;
        protected global::System.Web.UI.WebControls.TextBox txtSearchDate;
        protected global::System.Web.UI.WebControls.Button btnSearch;
        protected global::System.Web.UI.WebControls.GridView gvVouchers;
    }
}