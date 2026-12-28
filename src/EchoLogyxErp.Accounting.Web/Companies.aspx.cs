using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;
using EchoLogyxErp.Accounting.Web.App_Start;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class Companies : SecurePage
    {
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
                BindGrid();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            hfCompanyId.Value = "0";
            hfCreatedBy.Value = "0";
            lblModalTitle.Text = "Add company";
            lblModalSubtitle.Text = "Enter company identity and location.";
            ClearModalFields();
            ShowModal();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowModal();
                return;
            }

            try
            {
                var company = ReadModalFields();
                if (company.CompanyId == 0)
                {
                    CompanyService.CreateCompany(company);
                    ShowMessage("Company added.", isError: false);
                }
                else
                {
                    if (!CompanyService.UpdateCompany(company))
                    {
                        ShowMessage("Company could not be updated.", isError: true);
                        ShowModal();
                        return;
                    }

                    ShowMessage("Company updated.", isError: false);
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

        protected void gvCompanies_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!long.TryParse(e.CommandArgument?.ToString(), out var id))
            {
                return;
            }

            if (e.CommandName == "EditCompany")
            {
                var company = CompanyService.GetCompanyById(id);
                if (company == null)
                {
                    ShowMessage("Company not found.", isError: true);
                    return;
                }

                hfCompanyId.Value = company.CompanyId.ToString();
                hfCreatedBy.Value = company.CreatedBy.ToString();
                lblModalTitle.Text = "Edit company";
                lblModalSubtitle.Text = "Update company details, then click Save company.";
                LoadModalFields(company);
                ShowModal();
                return;
            }

            if (e.CommandName == "DeleteCompany")
            {
                if (CompanyService.DeleteCompany(id))
                {
                    ShowMessage("Company deleted.", isError: false);
                }
                else
                {
                    ShowMessage("Company could not be deleted.", isError: true);
                }

                BindGrid();
            }
        }

        private void BindGrid()
        {
            gvCompanies.DataSource = CompanyService.GetCompanies();
            gvCompanies.DataBind();
        }

        private Company ReadModalFields()
        {
            long.TryParse(hfCompanyId.Value, out var id);
            long.TryParse(hfCreatedBy.Value, out var createdBy);
            var isNew = id == 0;
            return new Company
            {
                CompanyId = id,
                CompanyCode = txtCompanyCode.Text.Trim(),
                CompanyName = txtCompanyName.Text.Trim(),
                Description = NullIfEmpty(txtDescription.Text),
                Prefix = NullIfEmpty(txtPrefix.Text),
                Address = NullIfEmpty(txtAddress.Text),
                CreatedBy = isNew ? PortalContext.CurrentUser.UserId : createdBy,
                UpdatedBy = PortalContext.CurrentUser.UserId
            };
        }

        private void LoadModalFields(Company company)
        {
            txtCompanyCode.Text = company.CompanyCode ?? string.Empty;
            txtCompanyName.Text = company.CompanyName ?? string.Empty;
            txtDescription.Text = company.Description ?? string.Empty;
            txtPrefix.Text = company.Prefix ?? string.Empty;
            txtAddress.Text = company.Address ?? string.Empty;
        }

        private void ClearModalFields()
        {
            txtCompanyCode.Text = string.Empty;
            txtCompanyName.Text = string.Empty;
            txtDescription.Text = string.Empty;
            txtPrefix.Text = string.Empty;
            txtAddress.Text = string.Empty;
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
                if (validator.ValidationGroup == "CompanyModal")
                {
                    validator.IsValid = true;
                }
            }
        }

        private void ShowModal()
        {
            ResetModalValidation();

            var script =
                "companyModalShow();" +
                "companyModalResetValidation('" + valSummary.ClientID + "');";

            ScriptManager.RegisterStartupScript(upCompanies, upCompanies.GetType(), "showCompanyModal", script, true);
        }

        private void HideModal()
        {
            ScriptManager.RegisterStartupScript(upCompanies, upCompanies.GetType(), "hideCompanyModal",
                "companyModalHide();", true);
        }
    }
}