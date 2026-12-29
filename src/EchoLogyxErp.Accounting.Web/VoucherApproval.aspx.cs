using System;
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
    public partial class VoucherApproval : SeniorExecutivePage
    {
        [Inject]
        public IVoucherPostingService VoucherPostingService { get; set; }

        [Inject]
        public ICompanyService CompanyService { get; set; }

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
                BindCompanies();
                BindPendingGrid();
            }
        }

        protected void ddlCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindPendingGrid();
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
            var code = accountCode?.ToString() ?? string.Empty;
            var name = accountName?.ToString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(code) && string.IsNullOrWhiteSpace(name))
            {
                return "—";
            }

            if (string.IsNullOrWhiteSpace(code))
            {
                return name;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                return code;
            }

            return code + " — " + name;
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
            var totalDebit = lines.Sum(l => l.DebitAmount);

            hfReviewVoucherId.Value = voucherId.ToString();
            lblReviewTitle.Text = "Voucher review — " + voucher.PostNo;
            lblReviewSubtitle.Text = BuildReviewSubtitle(voucher, voucherType);
            lblReviewPostNo.Text = string.IsNullOrWhiteSpace(voucher.PostNo) ? "—" : voucher.PostNo;
            lblReviewVoucherNo.Text = string.IsNullOrWhiteSpace(voucher.VoucherNo) ? "—" : voucher.VoucherNo;
            lblReviewPostDate.Text = voucher.PostDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            lblReviewStatus.Text = voucher.VoucherStatus ?? VoucherStatusCodes.Submitted;
            lblReviewType.Text = FormatVoucherType(voucherType);
            lblReviewTotal.Text = totalDebit.ToString("N2", CultureInfo.InvariantCulture);
            lblReviewReferenceNo.Text = string.IsNullOrWhiteSpace(voucher.ReferenceNo) ? "—" : voucher.ReferenceNo;
            lblReviewCheque.Text = FormatChequeDisplay(voucher);
            lblReviewPayInfo.Text = FormatPayInfo(voucher);
            lblReviewDescription.Text = string.IsNullOrWhiteSpace(voucher.Description) ? "—" : voucher.Description;

            hlReviewPdf.NavigateUrl = ResolveUrl("~/VoucherReportPdf.aspx?voucherId=" + voucherId);

            gvReviewLines.DataSource = lines;
            gvReviewLines.DataBind();

            ShowReviewModal();
        }

        private static string BuildReviewSubtitle(Voucher voucher, VoucherType voucherType)
        {
            var typePart = FormatVoucherType(voucherType);
            var created = voucher.CreatedDate.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            return typePart + " · Created " + created;
        }

        private static string FormatVoucherType(VoucherType voucherType)
        {
            if (voucherType == null)
            {
                return "—";
            }

            if (string.IsNullOrWhiteSpace(voucherType.TypeCode))
            {
                return string.IsNullOrWhiteSpace(voucherType.TypeName) ? "—" : voucherType.TypeName;
            }

            if (string.IsNullOrWhiteSpace(voucherType.TypeName))
            {
                return voucherType.TypeCode;
            }

            return voucherType.TypeCode + " — " + voucherType.TypeName;
        }

        private static string FormatChequeDisplay(Voucher voucher)
        {
            var hasNo = !string.IsNullOrWhiteSpace(voucher.ChequeNo);
            var hasDate = voucher.ChequeDate.HasValue;

            if (!hasNo && !hasDate)
            {
                return "—";
            }

            if (hasNo && hasDate)
            {
                return voucher.ChequeNo + " · " + voucher.ChequeDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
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

            return parts.Count == 0 ? "—" : string.Join(" · ", parts);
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

        private void BindCompanies()
        {
            ddlCompany.Items.Clear();
            foreach (var company in CompanyService.GetCompanies())
            {
                ddlCompany.Items.Add(new ListItem(
                    string.Format("{0} — {1}", company.CompanyCode, company.CompanyName),
                    company.CompanyId.ToString()));
            }

            if (ddlCompany.Items.Count == 0)
            {
                ddlCompany.Items.Add(new ListItem("-- No companies --", string.Empty));
            }
            else if (PortalContext.CurrentUser?.CompanyId > 0)
            {
                var item = ddlCompany.Items.FindByValue(PortalContext.CurrentUser.CompanyId.ToString());
                if (item != null)
                {
                    ddlCompany.SelectedValue = PortalContext.CurrentUser.CompanyId.ToString();
                }
            }
        }

        private bool TryGetCompanyId(out long companyId)
        {
            companyId = 0;
            if (long.TryParse(ddlCompany.SelectedValue, out companyId) && companyId > 0)
            {
                return true;
            }

            ShowMessage("Select a company.", isError: true);
            return false;
        }

        private bool TryGetCompanyIdSilent(out long companyId)
        {
            companyId = 0;
            return long.TryParse(ddlCompany.SelectedValue, out companyId) && companyId > 0;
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