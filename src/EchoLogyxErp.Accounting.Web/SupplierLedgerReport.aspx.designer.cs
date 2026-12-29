namespace EchoLogyxErp.Accounting.Web
{
    public partial class SupplierLedgerReport
    {
        protected global::System.Web.UI.WebControls.Label lblMessage;
        protected global::System.Web.UI.WebControls.TextBox slAccountSearch;
        protected global::System.Web.UI.WebControls.HiddenField hfSupplierAccountId;
        protected global::System.Web.UI.WebControls.CustomValidator valAccount;
        protected global::System.Web.UI.WebControls.TextBox txtFromDate;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valFromDate;
        protected global::System.Web.UI.WebControls.TextBox txtToDate;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valToDate;
        protected global::System.Web.UI.WebControls.CompareValidator valDateRange;
        protected global::System.Web.UI.WebControls.Button btnViewReport;
        protected global::System.Web.UI.WebControls.Panel pnlReport;
        protected global::Microsoft.Reporting.WebForms.ReportViewer rvSupplierLedger;
    }
}