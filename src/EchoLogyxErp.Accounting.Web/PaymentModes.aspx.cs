using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper;
using EchoLogyxErp.Accounting.Web.App_Start;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class PaymentModes : SecurePage
    {
        [Inject]
        public IPaymentModeService PaymentModeService { get; set; }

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
                BindFilterCompanies();
                BindGrid();
            }
        }

        protected void ddlFilterCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            hfPaymentModeId.Value = "0";
            lblModalTitle.Text = "Add payment mode";
            lblModalSubtitle.Text = "Select company and enter mode details.";
            ClearModalFields();
            BindModalCompanies(ddlFilterCompany.SelectedValue);
            ShowModal();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowModal();
                return;
            }

            if (!long.TryParse(ddlModalCompany.SelectedValue, out var companyId) || companyId <= 0)
            {
                ShowMessage("Please select a company.", isError: true);
                ShowModal();
                return;
            }

            try
            {
                var paymentMode = ReadModalFields(companyId);
                if (paymentMode.PaymentModeId == 0)
                {
                    var id = PaymentModeService.CreatePaymentMode(paymentMode);
                    if (id <= 0)
                    {
                        ShowMessage("Payment mode could not be added. The mode code may already exist for this company.", isError: true);
                        ShowModal();
                        return;
                    }

                    ShowMessage("Payment mode added.", isError: false);
                }
                else
                {
                    if (!PaymentModeService.UpdatePaymentMode(paymentMode))
                    {
                        ShowMessage("Payment mode could not be updated.", isError: true);
                        ShowModal();
                        return;
                    }

                    ShowMessage("Payment mode updated.", isError: false);
                }

                BindGrid();
                ResetModalValidation();
                HideModal();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
                ShowModal();
            }
        }

        protected void gvPaymentModes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!long.TryParse(e.CommandArgument?.ToString(), out var id))
            {
                return;
            }

            if (e.CommandName == "EditPaymentMode")
            {
                var paymentMode = PaymentModeService.GetPaymentModeById(id);
                if (paymentMode == null)
                {
                    ShowMessage("Payment mode not found.", isError: true);
                    return;
                }

                hfPaymentModeId.Value = paymentMode.PaymentModeId.ToString();
                lblModalTitle.Text = "Edit payment mode";
                lblModalSubtitle.Text = "Update payment mode details.";
                BindModalCompanies(paymentMode.CompanyId.ToString());
                LoadModalFields(paymentMode);
                ShowModal();
                return;
            }

            if (e.CommandName == "DeletePaymentMode")
            {
                if (PaymentModeService.DeletePaymentMode(id))
                {
                    ShowMessage("Payment mode deleted.", isError: false);
                }
                else
                {
                    ShowMessage("Payment mode could not be deleted. It may be mapped to voucher types or used on vouchers.", isError: true);
                }

                BindGrid();
            }
        }

        private void BindGrid()
        {
            if (!long.TryParse(ddlFilterCompany.SelectedValue, out var companyId) || companyId <= 0)
            {
                gvPaymentModes.DataSource = null;
                gvPaymentModes.DataBind();
                return;
            }

            gvPaymentModes.DataSource = PaymentModeService.GetPaymentModes(companyId);
            gvPaymentModes.DataBind();
        }

        private void BindFilterCompanies()
        {
            ddlFilterCompany.Items.Clear();
            foreach (var company in CompanyService.GetCompanies())
            {
                ddlFilterCompany.Items.Add(new ListItem(
                    UiDisplayText.FormatCodeAndName(company.CompanyCode, company.CompanyName),
                    company.CompanyId.ToString()));
            }

            if (ddlFilterCompany.Items.Count == 0)
            {
                ddlFilterCompany.Items.Add(new ListItem("-- No companies --", string.Empty));
            }
        }

        private void BindModalCompanies(string selectedCompanyId)
        {
            ddlModalCompany.Items.Clear();
            ddlModalCompany.Items.Add(new ListItem("-- Select company --", string.Empty));
            foreach (var company in CompanyService.GetCompanies())
            {
                ddlModalCompany.Items.Add(new ListItem(
                    UiDisplayText.FormatCodeAndName(company.CompanyCode, company.CompanyName),
                    company.CompanyId.ToString()));
            }

            if (!string.IsNullOrEmpty(selectedCompanyId))
            {
                var item = ddlModalCompany.Items.FindByValue(selectedCompanyId);
                if (item != null)
                {
                    ddlModalCompany.SelectedValue = selectedCompanyId;
                }
            }
        }

        private PaymentMode ReadModalFields(long companyId)
        {
            long.TryParse(hfPaymentModeId.Value, out var id);

            return new PaymentMode
            {
                PaymentModeId = id,
                CompanyId = companyId,
                ModeCode = txtModeCode.Text.Trim(),
                ModeName = txtModeName.Text.Trim(),
                ShortName = NullIfEmpty(txtShortName.Text),
                Remarks = NullIfEmpty(txtRemarks.Text)
            };
        }

        private void LoadModalFields(PaymentMode paymentMode)
        {
            txtModeCode.Text = paymentMode.ModeCode ?? string.Empty;
            txtModeName.Text = paymentMode.ModeName ?? string.Empty;
            txtShortName.Text = paymentMode.ShortName ?? string.Empty;
            txtRemarks.Text = paymentMode.Remarks ?? string.Empty;
        }

        private void ClearModalFields()
        {
            txtModeCode.Text = string.Empty;
            txtModeName.Text = string.Empty;
            txtShortName.Text = string.Empty;
            txtRemarks.Text = string.Empty;
        }

        private static string NullIfEmpty(string value)
        {
            var trimmed = value?.Trim();
            return string.IsNullOrEmpty(trimmed) ? null : trimmed;
        }

        private void ShowMessage(string text, bool isError)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = isError ? "alert alert-danger d-block" : "alert alert-success d-block";
            lblMessage.Visible = true;
        }

        private void ResetModalValidation()
        {
            foreach (BaseValidator validator in Page.Validators)
            {
                if (validator.ValidationGroup == "PaymentModeModal")
                {
                    validator.IsValid = true;
                }
            }
        }

        private void ShowModal()
        {
            ResetModalValidation();
            var script =
                "paymentModeModalShow();" +
                "paymentModeModalResetValidation('" + valSummary.ClientID + "');";
            ScriptManager.RegisterStartupScript(upPaymentModes, upPaymentModes.GetType(), "showPaymentModeModal", script, true);
        }

        private void HideModal()
        {
            ScriptManager.RegisterStartupScript(upPaymentModes, upPaymentModes.GetType(), "hidePaymentModeModal",
                "paymentModeModalHide();", true);
        }
    }
}