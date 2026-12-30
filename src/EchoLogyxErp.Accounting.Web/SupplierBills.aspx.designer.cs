namespace EchoLogyxErp.Accounting.Web
{
    public partial class SupplierBills
    {
        protected global::System.Web.UI.UpdatePanel upSupplierBills;
        protected global::System.Web.UI.WebControls.Label lblMessage;
        protected global::System.Web.UI.WebControls.Button btnNewBill;
        protected global::System.Web.UI.WebControls.TextBox txtSearchBillNo;
        protected global::System.Web.UI.WebControls.DropDownList ddlSearchSupplier;
        protected global::System.Web.UI.WebControls.DropDownList ddlSearchStatus;
        protected global::System.Web.UI.WebControls.TextBox txtSearchDate;
        protected global::System.Web.UI.WebControls.Button btnSearch;
        protected global::System.Web.UI.WebControls.GridView gvBills;
        protected global::System.Web.UI.WebControls.Label lblModalTitle;
        protected global::System.Web.UI.WebControls.HiddenField hfSupplierBillId;
        protected global::System.Web.UI.WebControls.Label lblModalMessage;
        protected global::System.Web.UI.WebControls.TextBox txtSupplierBillNo;
        protected global::System.Web.UI.WebControls.DropDownList ddlEntrySupplier;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valEntrySupplier;
        protected global::System.Web.UI.WebControls.TextBox txtBillDate;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valBillDate;
        protected global::System.Web.UI.WebControls.Label lblEntryStatus;
        protected global::System.Web.UI.WebControls.TextBox txtRemarks;
        protected global::System.Web.UI.WebControls.Label lblEntryTotal;
        protected global::System.Web.UI.WebControls.TextBox txtMrrReceiveFrom;
        protected global::System.Web.UI.WebControls.TextBox txtMrrReceiveTo;
        protected global::System.Web.UI.WebControls.Button btnFilterMrr;
        protected global::System.Web.UI.WebControls.Button btnClearMrrFilter;
        protected global::System.Web.UI.WebControls.GridView gvBillableMrr;
        protected global::System.Web.UI.WebControls.Button btnSaveDraft;
        protected global::System.Web.UI.WebControls.Button btnSubmitBill;
    }
}