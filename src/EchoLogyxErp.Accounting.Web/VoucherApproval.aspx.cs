using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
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

        private void LoadReviewModal(long voucherId, long companyId)
        {
            var voucher = VoucherPostingService.GetVoucher(voucherId);
            if (voucher == null || voucher.CompanyId != companyId)
            {
                ShowMessage("Voucher not found.", isError: true);
                return;
            }

            hfReviewVoucherId.Value = voucherId.ToString();
            lblReviewTitle.Text = "Voucher review — " + voucher.PostNo;
            lblReviewPostNo.Text = voucher.PostNo;
            lblReviewVoucherNo.Text = voucher.VoucherNo;
            lblReviewPostDate.Text = voucher.PostDate.ToString("yyyy-MM-dd");
            lblReviewStatus.Text = voucher.VoucherStatus ?? VoucherStatusCodes.Submitted;
            lblReviewDescription.Text = voucher.Description ?? "—";

            gvReviewLines.DataSource = VoucherPostingService.GetVoucherLines(voucherId).ToList();
            gvReviewLines.DataBind();

            ShowReviewModal();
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