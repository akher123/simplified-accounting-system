using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper;
using EchoLogyxErp.Accounting.Shared.Models;
using EchoLogyxErp.Accounting.Web.App_Start;
using Newtonsoft.Json;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class ChartOfAccounts : SecurePage
    {
        [Inject]
        public IChartOfAccountService ChartOfAccountService { get; set; }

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
                BindTree();
            }
        }

        protected void Page_LoadComplete(object sender, EventArgs e)
        {
            RegisterTreeRefreshScript();
        }

        protected void ddlFilterCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearFormServer();
            BindTree();
        }

        protected void btnAddMain_Click(object sender, EventArgs e)
        {
            ExecuteSave();
        }

        protected void btnAddMap_Click(object sender, EventArgs e)
        {
            ExecuteSave();
        }

        protected void btnAddChildMap_Click(object sender, EventArgs e)
        {
            hfChildControlCode.Value = "N";
            ExecuteSave();
        }

        protected void btnAddGl_Click(object sender, EventArgs e)
        {
            hfChildControlCode.Value = "G";
            ExecuteSave();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!TryGetCompanyId(out var companyId))
            {
                return;
            }

            try
            {
                var command = ReadCommand(companyId);
                ChartOfAccountService.UpdateChartOfAccount(command);
                ShowMessage("Updated successfully.", isError: false);
                ClearFormServer();
                BindTree();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
            }
        }

        protected void btnDeleteGl_Click(object sender, EventArgs e)
        {
            if (!TryGetCompanyId(out var companyId))
            {
                return;
            }

            if (!long.TryParse(hfRecordId.Value, out var accountId) || accountId <= 0)
            {
                ShowMessage("Select a GL account to delete.", isError: true);
                return;
            }

            try
            {
                ChartOfAccountService.DeleteGlAccount(companyId, accountId);
                ShowMessage("GL account deleted.", isError: false);
                ClearFormServer();
                BindTree();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
            }
        }

        private void ExecuteSave()
        {
            if (!TryGetCompanyId(out var companyId))
            {
                return;
            }

            if (!TryValidateSaveCommand(isGlSave: IsGlSaveAction()))
            {
                return;
            }

            try
            {
                var command = ReadCommand(companyId);
                ChartOfAccountService.SaveChartOfAccount(command);
                ShowMessage("Saved successfully.", isError: false);
                ClearFormServer();
                BindTree();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
            }
        }

        private bool IsGlSaveAction()
        {
            return string.Equals(hfChildControlCode.Value, "G", StringComparison.OrdinalIgnoreCase);
        }

        private bool TryValidateSaveCommand(bool isGlSave)
        {
            var controlCode = (hfControlCode.Value ?? string.Empty).Trim().ToUpperInvariant();

            if (isGlSave && controlCode != "N")
            {
                ShowMessage("Select a leaf map class in the tree, then click Add GL.", isError: true);
                return false;
            }

            if (isGlSave && (!long.TryParse(hfRecordId.Value, out var mapId) || mapId <= 0))
            {
                ShowMessage("Select a map class in the tree before adding an account head.", isError: true);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAccountName.Text))
            {
                ShowMessage("Name is required.", isError: true);
                return false;
            }

            return true;
        }

        private ChartOfAccountSaveCommand ReadCommand(long companyId)
        {
            long.TryParse(hfRecordId.Value, out var recordId);

            return new ChartOfAccountSaveCommand
            {
                CompanyId = companyId,
                RecordId = recordId,
                ControlCode = hfControlCode.Value,
                ChildControlCode = hfChildControlCode.Value,
                ParentCode = hfParentCode.Value,
                Code = hfCode.Value,
                MapCode = hfMapCode.Value,
                Name = txtAccountName.Text
            };
        }

        private bool TryGetCompanyId(out long companyId)
        {
            companyId = 0;
            if (!long.TryParse(ddlFilterCompany.SelectedValue, out companyId) || companyId <= 0)
            {
                ShowMessage("Please select a company.", isError: true);
                return false;
            }

            return true;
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

        private void BindTree()
        {
            if (!long.TryParse(ddlFilterCompany.SelectedValue, out var companyId) || companyId <= 0)
            {
                hfTreeJson.Value = "[]";
                return;
            }

            var tree = ChartOfAccountService.GetChartOfAccount(companyId);
            hfTreeJson.Value = JsonConvert.SerializeObject(tree);
        }

        private void ClearFormServer()
        {
            hfRecordId.Value = "0";
            hfControlCode.Value = string.Empty;
            hfParentCode.Value = string.Empty;
            hfCode.Value = string.Empty;
            hfMapCode.Value = string.Empty;
            hfHasChildMaps.Value = "0";
            hfHasGlHeads.Value = "0";
            hfChildControlCode.Value = string.Empty;
            txtParentCode.Text = string.Empty;
            txtCode.Text = string.Empty;
            txtAccountName.Text = string.Empty;
        }

        private void ShowMessage(string text, bool isError)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = isError ? "alert alert-danger d-block" : "alert alert-success d-block";
            lblMessage.Visible = true;
        }

        private void RegisterTreeRefreshScript()
        {
            ScriptManager.RegisterStartupScript(
                upChartOfAccounts,
                upChartOfAccounts.GetType(),
                "coaTreeRefresh",
                "if (window.coaTreeRefresh) { window.coaTreeRefresh(); }",
                true);
        }
    }
}