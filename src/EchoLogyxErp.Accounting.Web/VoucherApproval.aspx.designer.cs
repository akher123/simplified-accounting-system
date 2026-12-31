namespace EchoLogyxErp.Accounting.Web
{
    public partial class VoucherApproval
    {
        protected global::System.Web.UI.UpdatePanel upVoucherApproval;
        protected global::System.Web.UI.WebControls.Label lblMessage;
        protected global::System.Web.UI.WebControls.Button btnRefresh;
        protected global::System.Web.UI.WebControls.TextBox txtSearchPostNo;
        protected global::System.Web.UI.WebControls.TextBox txtSearchVoucherNo;
        protected global::System.Web.UI.WebControls.TextBox txtSearchDate;
        protected global::System.Web.UI.WebControls.Button btnSearch;
        protected global::System.Web.UI.WebControls.GridView gvPending;
        protected global::System.Web.UI.WebControls.HiddenField hfRejectVoucherId;
        protected global::System.Web.UI.WebControls.Label lblRejectSubtitle;
        protected global::System.Web.UI.WebControls.ValidationSummary valRejectSummary;
        protected global::System.Web.UI.WebControls.TextBox txtRejectionReason;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valRejectionReason;
        protected global::System.Web.UI.WebControls.Button btnConfirmReject;
        protected global::System.Web.UI.WebControls.Label lblReviewTitle;
        protected global::System.Web.UI.WebControls.Label lblReviewSubtitle;
        protected global::System.Web.UI.WebControls.Label lblReviewPostNo;
        protected global::System.Web.UI.WebControls.Label lblReviewVoucherNo;
        protected global::System.Web.UI.WebControls.Label lblReviewPostDate;
        protected global::System.Web.UI.WebControls.Label lblReviewStatus;
        protected global::System.Web.UI.WebControls.Label lblReviewType;
        protected global::System.Web.UI.WebControls.Panel pnlReviewPayment;
        protected global::System.Web.UI.WebControls.Label lblReviewPayInfo;
        protected global::System.Web.UI.WebControls.Panel pnlReviewCheque;
        protected global::System.Web.UI.WebControls.Label lblReviewCheque;
        protected global::System.Web.UI.WebControls.Label lblReviewReferenceNo;
        protected global::System.Web.UI.WebControls.Label lblReviewDescription;
        protected global::System.Web.UI.WebControls.GridView gvReviewLines;
        protected global::System.Web.UI.WebControls.Label lblReviewDebitTotal;
        protected global::System.Web.UI.WebControls.Label lblReviewCreditTotal;
        protected global::System.Web.UI.WebControls.Label lblReviewBalanceStatus;
        protected global::System.Web.UI.WebControls.HiddenField hfReviewVoucherId;
        protected global::System.Web.UI.WebControls.HyperLink hlReviewPdf;
        protected global::System.Web.UI.WebControls.Button btnReviewApprove;
        protected global::System.Web.UI.WebControls.Button btnReviewReject;
    }
}