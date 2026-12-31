namespace EchoLogyxErp.Accounting.Web
{
    public partial class SupplierBillVerification
    {
        protected global::System.Web.UI.UpdatePanel upVerification;
        protected global::System.Web.UI.WebControls.Label lblMessage;
        protected global::System.Web.UI.WebControls.Button btnRefresh;
        protected global::System.Web.UI.WebControls.TextBox txtSearchBillNo;
        protected global::System.Web.UI.WebControls.TextBox txtSearchDate;
        protected global::System.Web.UI.WebControls.Button btnSearch;
        protected global::System.Web.UI.WebControls.GridView gvPending;
        protected global::System.Web.UI.WebControls.Label lblReasonModalTitle;
        protected global::System.Web.UI.WebControls.HiddenField hfReasonBillId;
        protected global::System.Web.UI.WebControls.HiddenField hfReasonAction;
        protected global::System.Web.UI.WebControls.ValidationSummary valReasonSummary;
        protected global::System.Web.UI.WebControls.Label lblReasonPrompt;
        protected global::System.Web.UI.WebControls.TextBox txtReason;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valReasonRequired;
        protected global::System.Web.UI.WebControls.Button btnConfirmReason;
        protected global::System.Web.UI.WebControls.Label lblReviewTitle;
        protected global::System.Web.UI.WebControls.Label lblReviewSubtitle;
        protected global::System.Web.UI.WebControls.Label lblReviewBillNo;
        protected global::System.Web.UI.WebControls.Label lblReviewStatus;
        protected global::System.Web.UI.WebControls.Label lblReviewBillDate;
        protected global::System.Web.UI.WebControls.Label lblReviewTotal;
        protected global::System.Web.UI.WebControls.Label lblReviewStoreSummary;
        protected global::System.Web.UI.WebControls.Label lblReviewRemarks;
        protected global::System.Web.UI.WebControls.GridView gvReviewLines;
        protected global::System.Web.UI.WebControls.GridView gvJournalPreview;
        protected global::System.Web.UI.WebControls.Label lblJournalDebitTotal;
        protected global::System.Web.UI.WebControls.Label lblJournalCreditTotal;
        protected global::System.Web.UI.WebControls.Label lblJournalBalanceStatus;
        protected global::System.Web.UI.WebControls.HiddenField hfReviewBillId;
        protected global::System.Web.UI.WebControls.Button btnReviewAccept;
        protected global::System.Web.UI.WebControls.Button btnReviewReject;
        protected global::System.Web.UI.WebControls.Button btnReviewReturn;
    }
}