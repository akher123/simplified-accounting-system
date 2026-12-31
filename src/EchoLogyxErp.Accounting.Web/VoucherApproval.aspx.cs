using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper;
using EchoLogyxErp.Accounting.Shared.Models;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;
using EchoLogyxErp.Accounting.Web.App_Start;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class VoucherApproval : SeniorExecutivePage
    {
        [Inject]
        public IVoucherPostingService VoucherPostingService { get; set; }

        [Inject]
        public IVoucherTypeService VoucherTypeService { get; set; }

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
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            var name = e.CommandName ?? string.Empty;

            if (string.Equals(name, "ApproveVoucher", StringComparison.OrdinalIgnoreCase))
            {
                if (!long.TryParse(e.CommandArgument?.ToString(), out var voucherId) || voucherId <= 0)
                {
                    return;
                }

                try
                {
                    VoucherPostingService.ApproveVoucher(voucherId, companyId, userId);
                    ShowMessage("Voucher approved.", isError: false);
                    BindPendingGrid();
                }
                catch (ArgumentException ex)
                {
                    ShowMessage(ex.Message, isError: true);
                }

                return;
            }

            if (string.Equals(name, "RejectVoucher", StringComparison.OrdinalIgnoreCase))
            {
                if (!long.TryParse(e.CommandArgument?.ToString(), out var voucherId) || voucherId <= 0)
                {
                    return;
                }

                hfRejectVoucherId.Value = voucherId.ToString();
                txtRejectionReason.Text = string.Empty;
                ResetRejectValidation();
                ShowRejectModal();
                return;
            }

            if (string.Equals(name, "ReviewVoucher", StringComparison.OrdinalIgnoreCase))
            {
                var index = Convert.ToInt32(e.CommandArgument);
                if (index < 0 || index >= gvPending.Rows.Count)
                {
                    return;
                }

                var voucherId = (long)gvPending.DataKeys[index].Value;
                LoadReviewModal(voucherId, companyId);
            }
        }

        protected void btnConfirmReject_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowRejectModal();
                return;
            }

            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            if (!long.TryParse(hfRejectVoucherId.Value, out var voucherId) || voucherId <= 0)
            {
                ShowMessage("Select a voucher to reject.", isError: true);
                return;
            }

            try
            {
                VoucherPostingService.RejectVoucher(voucherId, companyId, userId, txtRejectionReason.Text);
                ShowMessage("Voucher rejected.", isError: false);
                HideRejectModal();
                BindPendingGrid();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
                ShowRejectModal();
            }
        }

        protected void btnReviewApprove_Click(object sender, EventArgs e)
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            if (!long.TryParse(hfReviewVoucherId.Value, out var voucherId) || voucherId <= 0)
            {
                return;
            }

            try
            {
                VoucherPostingService.ApproveVoucher(voucherId, companyId, userId);
                HideReviewModal();
                ShowMessage("Voucher approved.", isError: false);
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
            if (!long.TryParse(hfReviewVoucherId.Value, out var voucherId) || voucherId <= 0)
            {
                return;
            }

            hfRejectVoucherId.Value = voucherId.ToString();
            txtRejectionReason.Text = string.Empty;
            HideReviewModal();
            ResetRejectValidation();
            ShowRejectModal();
        }

        protected string FormatAccountLine(object accountCode, object accountName)
        {
            return UiDisplayText.FormatCodeAndName(
                accountCode?.ToString(),
                accountName?.ToString());
        }

        private void LoadReviewModal(long voucherId, long companyId)
        {
            var voucher = VoucherPostingService.GetVoucher(voucherId);
            if (voucher == null || voucher.CompanyId != companyId)
            {
                ShowMessage("Voucher not found.", isError: true);
                return;
            }

            var voucherType = voucher.VoucherTypeId > 0
                ? VoucherTypeService.GetVoucherTypeById(voucher.VoucherTypeId)
                : null;
            var lines = VoucherPostingService.GetVoucherLines(voucherId).ToList();

            hfReviewVoucherId.Value = voucherId.ToString();
            lblReviewTitle.Text = UiDisplayText.FormatTitle("Voucher review", voucher.PostNo);
            lblReviewSubtitle.Text = BuildReviewSubtitle(voucher, voucherType);
            lblReviewPostNo.Text = UiDisplayText.OrEmpty(voucher.PostNo);
            lblReviewVoucherNo.Text = UiDisplayText.OrEmpty(voucher.VoucherNo);
            lblReviewPostDate.Text = voucher.PostDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            lblReviewStatus.Text = voucher.VoucherStatus ?? VoucherStatusCodes.Submitted;
            lblReviewType.Text = FormatVoucherType(voucherType);
            lblReviewReferenceNo.Text = UiDisplayText.OrEmpty(voucher.ReferenceNo);

            var chequeDisplay = FormatChequeDisplay(voucher);
            lblReviewCheque.Text = chequeDisplay;
            pnlReviewCheque.Visible = !string.IsNullOrWhiteSpace(chequeDisplay);

            var payInfo = FormatPayInfo(voucher);
            lblReviewPayInfo.Text = payInfo;
            pnlReviewPayment.Visible = !string.IsNullOrWhiteSpace(payInfo);

            lblReviewDescription.Text = UiDisplayText.OrEmpty(voucher.Description);

            hlReviewPdf.NavigateUrl = ResolveUrl("~/VoucherReportPdf.aspx?voucherId=" + voucherId);

            gvReviewLines.DataSource = lines;
            gvReviewLines.DataBind();
            BindReviewLineTotals(lines);

            ShowReviewModal();
        }

        private void BindReviewLineTotals(IList<VoucherLineListItem> lines)
        {
            if (lines == null || lines.Count == 0)
            {
                lblReviewDebitTotal.Text = "0.000";
                lblReviewCreditTotal.Text = "0.000";
                lblReviewBalanceStatus.Visible = false;
                return;
            }

            var debitTotal = Math.Round(lines.Sum(l => l.DebitAmount), 2);
            var creditTotal = Math.Round(lines.Sum(l => l.CreditAmount), 2);
            var isBalanced = debitTotal == creditTotal && debitTotal > 0;

            lblReviewDebitTotal.Text = debitTotal.ToString("N3", CultureInfo.InvariantCulture);
            lblReviewCreditTotal.Text = creditTotal.ToString("N3", CultureInfo.InvariantCulture);
            lblReviewBalanceStatus.Text = isBalanced ? "Balanced" : "Out of balance";
            lblReviewBalanceStatus.CssClass = isBalanced ? "vp-chip vp-balance-ok" : "vp-chip vp-balance-bad";
            lblReviewBalanceStatus.Visible = true;
        }

        private static string BuildReviewSubtitle(Voucher voucher, VoucherType voucherType)
        {
            var typePart = FormatVoucherType(voucherType);
            var created = voucher.CreatedDate.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            return typePart + UiDisplayText.InlinePartSeparator + "Created " + created;
        }

        private static string FormatVoucherType(VoucherType voucherType)
        {
            if (voucherType == null)
            {
                return UiDisplayText.Empty;
            }

            return UiDisplayText.FormatCodeAndName(voucherType.TypeCode, voucherType.TypeName);
        }

        private static string FormatChequeDisplay(Voucher voucher)
        {
            var hasNo = !string.IsNullOrWhiteSpace(voucher.ChequeNo);
            var hasDate = voucher.ChequeDate.HasValue;

            if (!hasNo && !hasDate)
            {
                return UiDisplayText.Empty;
            }

            if (hasNo && hasDate)
            {
                return UiDisplayText.JoinInlineParts(
                    voucher.ChequeNo,
                    voucher.ChequeDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            }

            if (hasNo)
            {
                return voucher.ChequeNo;
            }

            return voucher.ChequeDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private static string FormatPayInfo(Voucher voucher)
        {
            var parts = new[] { voucher.PayType, voucher.AccountName }
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .ToList();

            return parts.Count == 0 ? UiDisplayText.Empty : string.Join(UiDisplayText.InlinePartSeparator, parts);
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

            var rows = VoucherPostingService.SearchVouchers(
                companyId,
                txtSearchPostNo.Text.Trim(),
                txtSearchVoucherNo.Text.Trim(),
                searchDate,
                VoucherStatusCodes.Submitted,
                1,
                100).ToList();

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

        private void ResetRejectValidation()
        {
            foreach (BaseValidator validator in Page.Validators)
            {
                if (validator.ValidationGroup == "RejectReason")
                {
                    validator.IsValid = true;
                }
            }
        }

        private void ShowRejectModal()
        {
            ResetRejectValidation();
            var script =
                "voucherApprovalRejectModalShow();" +
                "voucherApprovalRejectModalResetValidation('" + valRejectSummary.ClientID + "');";
            ScriptManager.RegisterStartupScript(upVoucherApproval, upVoucherApproval.GetType(), "showRejectModal", script, true);
        }

        private void HideRejectModal()
        {
            ScriptManager.RegisterStartupScript(upVoucherApproval, upVoucherApproval.GetType(), "hideRejectModal",
                "voucherApprovalRejectModalHide();", true);
        }

        private void ShowReviewModal()
        {
            ScriptManager.RegisterStartupScript(upVoucherApproval, upVoucherApproval.GetType(), "showReviewModal",
                "voucherApprovalDetailModalShow();", true);
        }

        private void HideReviewModal()
        {
            ScriptManager.RegisterStartupScript(upVoucherApproval, upVoucherApproval.GetType(), "hideReviewModal",
                "voucherApprovalDetailModalHide();", true);
        }
    }
}