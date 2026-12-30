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
    public partial class CostCenters : AdminPage
    {
        [Inject]
        public ICostCenterService CostCenterService { get; set; }

        [Inject]
        public ICostCenterGroupService CostCenterGroupService { get; set; }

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

        protected void ddlModalCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindModalCostCenterGroups(ddlModalCompany.SelectedValue, null);
            ConfigureCodeFieldsForModal(isEdit: long.TryParse(hfCostCenterId.Value, out var id) && id > 0);
            ShowModal();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            hfCostCenterId.Value = "0";
            lblModalTitle.Text = "Add cost center";
            lblModalSubtitle.Text = "Select company and group, then enter the cost center name.";
            ClearModalFields();
            BindModalCompanies(ddlFilterCompany.SelectedValue);
            BindModalCostCenterGroups(ddlModalCompany.SelectedValue, null);
            ConfigureCodeFieldsForModal(isEdit: false);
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

            if (!long.TryParse(ddlModalCostCenterGroup.SelectedValue, out var groupId) || groupId <= 0)
            {
                ShowMessage("No cost center group is available for the selected company. Add a group first.", isError: true);
                ShowModal();
                return;
            }

            try
            {
                var costCenter = ReadModalFields(companyId, groupId);
                if (costCenter.CostCenterId == 0)
                {
                    var id = CostCenterService.CreateCostCenter(costCenter);
                    if (id <= 0)
                    {
                        ShowMessage("Cost center could not be added. The code sequence may be full (999) or data is invalid.", isError: true);
                        ShowModal();
                        return;
                    }

                    ShowMessage("Cost center added.", isError: false);
                }
                else
                {
                    if (!CostCenterService.UpdateCostCenter(costCenter))
                    {
                        ShowMessage("Cost center could not be updated.", isError: true);
                        ShowModal();
                        return;
                    }

                    ShowMessage("Cost center updated.", isError: false);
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

        protected void gvCostCenters_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!long.TryParse(e.CommandArgument?.ToString(), out var id))
            {
                return;
            }

            if (e.CommandName == "EditCostCenter")
            {
                var costCenter = CostCenterService.GetCostCenterById(id);
                if (costCenter == null)
                {
                    ShowMessage("Cost center not found.", isError: true);
                    return;
                }

                hfCostCenterId.Value = costCenter.CostCenterId.ToString();
                lblModalTitle.Text = "Edit cost center";
                lblModalSubtitle.Text = "Update company, group, or details. Code cannot be changed.";
                BindModalCompanies(costCenter.CompanyId.ToString());
                BindModalCostCenterGroups(costCenter.CompanyId.ToString(), costCenter.CostCenterGroupId.ToString());
                LoadModalFields(costCenter);
                ConfigureCodeFieldsForModal(isEdit: true);
                ShowModal();
                return;
            }

            if (e.CommandName == "DeleteCostCenter")
            {
                if (CostCenterService.DeleteCostCenter(id))
                {
                    ShowMessage("Cost center deleted.", isError: false);
                }
                else
                {
                    ShowMessage("Cost center could not be deleted. It may be in use on vouchers.", isError: true);
                }

                BindGrid();
            }
        }

        private void BindGrid()
        {
            if (!long.TryParse(ddlFilterCompany.SelectedValue, out var companyId) || companyId <= 0)
            {
                gvCostCenters.DataSource = null;
                gvCostCenters.DataBind();
                return;
            }

            gvCostCenters.DataSource = CostCenterService.GetCostCenters(companyId);
            gvCostCenters.DataBind();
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

        private void BindModalCostCenterGroups(string companyIdValue, string selectedGroupId)
        {
            ddlModalCostCenterGroup.Items.Clear();
            ddlModalCostCenterGroup.Items.Add(new ListItem("-- Select group --", string.Empty));

            if (!long.TryParse(companyIdValue, out var companyId) || companyId <= 0)
            {
                return;
            }

            foreach (var group in CostCenterGroupService.GetCostCenterGroups(companyId))
            {
                ddlModalCostCenterGroup.Items.Add(new ListItem(group.GroupName, group.CostCenterGroupId.ToString()));
            }

            if (!string.IsNullOrEmpty(selectedGroupId))
            {
                var item = ddlModalCostCenterGroup.Items.FindByValue(selectedGroupId);
                if (item != null)
                {
                    ddlModalCostCenterGroup.SelectedValue = selectedGroupId;
                }
            }
        }

        private CostCenter ReadModalFields(long companyId, long groupId)
        {
            long.TryParse(hfCostCenterId.Value, out var id);

            return new CostCenter
            {
                CostCenterId = id,
                CompanyId = companyId,
                CostCenterGroupId = groupId,
                CostCenterName = txtCostCenterName.Text.Trim(),
                Remarks = NullIfEmpty(txtRemarks.Text),
                CostCenterCode = txtCostCenterCode.Text.Trim()
            };
        }

        private void LoadModalFields(CostCenter costCenter)
        {
            txtCostCenterCode.Text = costCenter.CostCenterCode ?? string.Empty;
            txtCostCenterName.Text = costCenter.CostCenterName ?? string.Empty;
            txtRemarks.Text = costCenter.Remarks ?? string.Empty;
        }

        private void ClearModalFields()
        {
            txtCostCenterCode.Text = string.Empty;
            txtCostCenterName.Text = string.Empty;
            txtRemarks.Text = string.Empty;
        }

        private void ConfigureCodeFieldsForModal(bool isEdit)
        {
            if (isEdit)
            {
                lblCodeHint.Visible = false;
                txtCostCenterCode.Visible = true;
            }
            else
            {
                txtCostCenterCode.Text = string.Empty;
                txtCostCenterCode.Visible = false;
                lblCodeHint.Visible = true;
            }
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
                if (validator.ValidationGroup == "CostCenterModal")
                {
                    validator.IsValid = true;
                }
            }
        }

        private void ShowModal()
        {
            ResetModalValidation();

            var script =
                "costCenterModalShow();" +
                "costCenterModalResetValidation('" + valSummary.ClientID + "');";

            ScriptManager.RegisterStartupScript(upCostCenters, upCostCenters.GetType(), "showCostCenterModal", script, true);
        }

        private void HideModal()
        {
            ScriptManager.RegisterStartupScript(upCostCenters, upCostCenters.GetType(), "hideCostCenterModal",
                "costCenterModalHide();", true);
        }
    }
}