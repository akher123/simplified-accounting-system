using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;
using EchoLogyxErp.Accounting.Web.App_Start;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class SupplierBillVerification : AccountantExecutivePage
    {
        private const string ActionReject = "Reject";
        private const string ActionReturn = "Return";

        [Inject]
        public ISupplierBillService SupplierBillService { get; set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            NinjectWebCommon.Kernel.Inject(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!TryGetSessionCompanyIdSilent(out _))
                {
                    ShowMessage(NoCompanyAssignedMessage, isError: true);
                }

                BindPendingGrid();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BindPendingGrid();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindPendingGrid();
        }

        protected void gvPending_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out _))
            {
                return;
            }

            var name = e.CommandName ?? string.Empty;

            if (string.Equals(name, "ReviewBill", StringComparison.OrdinalIgnoreCase))
            {
                var index = Convert.ToInt32(e.CommandArgument);
                if (index < 0 || index >= gvPending.Rows.Count)
                {
                    return;
                }

                var billId = Convert.ToInt64(gvPending.DataKeys[index].Value);
                LoadReviewModal(billId, companyId);
                return;
            }
        }

        protected void btnReviewAccept_Click(object sender, EventArgs e)
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            if (!long.TryParse(hfReviewBillId.Value, out var billId) || billId <= 0)
            {
                return;
            }

            try
            {
                var acceptMessage = SupplierBillService.Accept(billId, companyId, userId);
                HideReviewModal();
                ShowMessage(acceptMessage, isError: false);
                BindPendingGrid();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
                ShowReviewModal();
            }
        }

        protected void btnReviewReject_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(hfReviewBillId.Value, out var billId) || billId <= 0)
            {
                return;
            }

            PrepareReasonModal(billId, ActionReject, "Reject supplier bill", "Rejection reason *", requireReason: true);
        }

        protected void btnReviewReturn_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(hfReviewBillId.Value, out var billId) || billId <= 0)
            {
                return;
            }

            PrepareReasonModal(billId, ActionReturn, "Return for correction", "Comments (optional)", requireReason: false);
        }

        protected void btnConfirmReason_Click(object sender, EventArgs e)
        {
            var action = hfReasonAction.Value ?? string.Empty;
            var requireReason = string.Equals(action, ActionReject, StringComparison.OrdinalIgnoreCase);
            if (requireReason && !Page.IsValid)
            {
                ShowReasonModal();
                return;
            }

            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            if (!long.TryParse(hfReasonBillId.Value, out var billId) || billId <= 0)
            {
                return;
            }

            try
            {
                if (string.Equals(action, ActionReject, StringComparison.OrdinalIgnoreCase))
                {
                    SupplierBillService.Reject(billId, companyId, userId, txtReason.Text);
                }
                else if (string.Equals(action, ActionReturn, StringComparison.OrdinalIgnoreCase))
                {
                    SupplierBillService.ReturnForCorrection(billId, companyId, userId, txtReason.Text);
                }

                HideReasonModal();
                HideReviewModal();
                ShowMessage("Verification action completed.", isError: false);
                BindPendingGrid();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
                ShowReasonModal();
            }
        }

        protected string FormatStoreLine(object accountCode, object accountName)
        {
            return UiDisplayText.FormatCodeAndName(
                accountCode?.ToString(),
                accountName?.ToString());
        }

        private void LoadReviewModal(long billId, long companyId)
        {
            var bill = SupplierBillService.GetSupplierBill(billId, companyId);
            if (bill == null)
            {
                ShowMessage("Supplier bill not found.", isError: true);
                return;
            }

            var lines = SupplierBillService.GetSupplierBillDetails(billId).ToList();

            hfReviewBillId.Value = billId.ToString();
            lblReviewTitle.Text = UiDisplayText.FormatTitle("Supplier bill", bill.SupplierBillNo);
            lblReviewSubtitle.Text = BuildReviewSubtitle(bill);
            lblReviewBillNo.Text = bill.SupplierBillNo;
            lblReviewStatus.Text = bill.Status ?? SupplierBillStatusCodes.Submitted;
            lblReviewBillDate.Text = bill.BillDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            lblReviewTotal.Text = bill.TotalAmount.ToString("N3", CultureInfo.InvariantCulture);
            lblReviewStoreSummary.Text = BuildStoreSummary(lines);
            lblReviewRemarks.Text = UiDisplayText.OrEmpty(bill.Remarks);

            gvReviewLines.DataSource = lines;
            gvReviewLines.DataBind();

            var journalLines = SupplierBillService.GetJournalPreview(billId, companyId).ToList();
            gvJournalPreview.DataSource = journalLines;
            gvJournalPreview.DataBind();
            BindJournalPreviewTotals(journalLines);

            ShowReviewModal();
        }

        private void BindJournalPreviewTotals(IList<SupplierBillJournalPreviewLine> journalLines)
        {
            if (journalLines == null || journalLines.Count == 0)
            {
                lblJournalDebitTotal.Text = "0.00";
                lblJournalCreditTotal.Text = "0.00";
                lblJournalBalanceStatus.Visible = false;
                return;
            }

            var debitTotal = Math.Round(journalLines.Sum(l => l.DebitAmount), 2);
            var creditTotal = Math.Round(journalLines.Sum(l => l.CreditAmount), 2);
            var isBalanced = debitTotal == creditTotal && debitTotal > 0;

            lblJournalDebitTotal.Text = debitTotal.ToString("N2", CultureInfo.InvariantCulture);
            lblJournalCreditTotal.Text = creditTotal.ToString("N2", CultureInfo.InvariantCulture);
            lblJournalBalanceStatus.Text = isBalanced ? "Balanced" : "Out of balance";
            lblJournalBalanceStatus.CssClass = isBalanced ? "vp-chip vp-balance-ok" : "vp-chip vp-balance-bad";
            lblJournalBalanceStatus.Visible = true;
        }

        private static string BuildReviewSubtitle(SupplierBill bill)
        {
            var supplier = string.IsNullOrWhiteSpace(bill.SupplierName) ? "Supplier" : bill.SupplierName;
            if (bill.SubmittedDate.HasValue)
            {
                return supplier + UiDisplayText.InlinePartSeparator + "Submitted "
                    + bill.SubmittedDate.Value.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            }

            return supplier;
        }

        private static string BuildStoreSummary(IList<SupplierBillDetailListItem> lines)
        {
            if (lines == null || lines.Count == 0)
            {
                return UiDisplayText.Empty;
            }

            var stores = lines
                .Where(l => l.AccountId > 0)
                .GroupBy(l => l.AccountId)
                .Select(g =>
                {
                    var first = g.First();
                    return new
                    {
                        first.AccountId,
                        Display = FormatStoreDisplay(first.AccountCode, first.AccountName)
                    };
                })
                .ToList();

            if (stores.Count == 0)
            {
                return UiDisplayText.Empty;
            }

            if (stores.Count == 1)
            {
                var s = stores[0];
                return s.Display + " (ID " + s.AccountId + ")";
            }

            var codes = string.Join(", ", stores.Select(s => s.Display).Distinct());
            return string.Format(
                CultureInfo.InvariantCulture,
                "Multiple stores ({0} GL accounts){1}{2}",
                stores.Count,
                UiDisplayText.TitleSeparator,
                codes);
        }

        private static string FormatStoreDisplay(string accountCode, string accountName)
        {
            return UiDisplayText.FormatCodeAndName(accountCode, accountName);
        }

        private void PrepareReasonModal(long billId, string action, string title, string prompt, bool requireReason)
        {
            hfReasonBillId.Value = billId.ToString();
            hfReasonAction.Value = action;
            lblReasonModalTitle.Text = title;
            lblReasonPrompt.Text = prompt;
            txtReason.Text = string.Empty;
            valReasonRequired.Enabled = requireReason;
            valReasonRequired.Visible = requireReason;
            foreach (BaseValidator validator in Page.Validators)
            {
                if (validator.ValidationGroup == "BillReason")
                {
                    validator.IsValid = true;
                }
            }

            ShowReasonModal();
        }

        private void BindPendingGrid()
        {
            if (!TryGetCompanyIdSilent(out var companyId))
            {
                gvPending.DataSource = null;
                gvPending.DataBind();
                return;
            }

            DateTime? searchDate = null;
            if (DateTime.TryParse(txtSearchDate.Text, out var d))
            {
                searchDate = d.Date;
            }

            var rows = SupplierBillService.SearchSupplierBills(
                companyId,
                txtSearchBillNo.Text.Trim(),
                null,
                SupplierBillStatusCodes.Submitted,
                searchDate,
                1,
                50).ToList();

            gvPending.DataSource = rows;
            gvPending.DataBind();
        }

        private bool TryGetCompanyId(out long companyId)
        {
            if (TryGetSessionCompanyIdSilent(out companyId))
            {
                return true;
            }

            ShowMessage(NoCompanyAssignedMessage, isError: true);
            return false;
        }

        private bool TryGetCompanyIdSilent(out long companyId)
        {
            return TryGetSessionCompanyIdSilent(out companyId);
        }

        private bool TryGetUserId(out long userId)
        {
            userId = PortalContext.CurrentUser?.UserId ?? 0;
            if (userId > 0)
            {
                return true;
            }

            ShowMessage("Your session is missing user context. Sign in again.", isError: true);
            return false;
        }

        private void ShowMessage(string text, bool isError)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = isError ? "alert alert-danger d-block" : "alert alert-success d-block";
            lblMessage.Visible = true;
        }

        private void ShowReviewModal()
        {
            ScriptManager.RegisterStartupScript(
                upVerification,
                upVerification.GetType(),
                "showBillReview" + DateTime.UtcNow.Ticks,
                "supplierBillReviewModalShow();",
                true);
        }

        private void HideReviewModal()
        {
            ScriptManager.RegisterStartupScript(
                upVerification,
                upVerification.GetType(),
                "hideBillReview",
                "supplierBillReviewModalHide();",
                true);
        }

        private void ShowReasonModal()
        {
            ScriptManager.RegisterStartupScript(
                upVerification,
                upVerification.GetType(),
                "showBillReason" + DateTime.UtcNow.Ticks,
                "supplierBillReasonModalShow();",
                true);
        }

        private void HideReasonModal()
        {
            ScriptManager.RegisterStartupScript(
                upVerification,
                upVerification.GetType(),
                "hideBillReason",
                "supplierBillReviewModalHide();",
                true);
        }
    }
}