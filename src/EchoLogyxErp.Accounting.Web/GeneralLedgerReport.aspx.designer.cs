namespace EchoLogyxErp.Accounting.Web
{
    public partial class GeneralLedgerReport
    {
        protected global::System.Web.UI.WebControls.Label lblMessage;
        protected global::System.Web.UI.WebControls.TextBox glAccountSearch;
        protected global::System.Web.UI.WebControls.HiddenField hfAccountId;
        protected global::System.Web.UI.WebControls.CustomValidator valAccount;
        protected global::System.Web.UI.WebControls.TextBox txtFromDate;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valFromDate;
        protected global::System.Web.UI.WebControls.TextBox txtToDate;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valToDate;
        protected global::System.Web.UI.WebControls.CompareValidator valDateRange;
        protected global::System.Web.UI.WebControls.Button btnViewReport;
        protected global::System.Web.UI.WebControls.Panel pnlReportPlaceholder;
        protected global::System.Web.UI.WebControls.Panel pnlReport;
        protected global::Microsoft.Reporting.WebForms.ReportViewer rvGeneralLedger;
    }
}