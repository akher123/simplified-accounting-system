using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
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
    public partial class MaterialReceive : SecurePage
    {
        [Inject]
        public IMaterialReceiveService MaterialReceiveService { get; set; }

        [Inject]
        public ISupplierService SupplierService { get; set; }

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
                else
                {
                    BindMaterialReceiveGrid();
                }
            }

            RegisterItemScript();
        }

        protected void btnNewMRR_Click(object sender, EventArgs e)
        {
            BeginNewMaterialReceiveEntry();
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            BeginNewMaterialReceiveEntry();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvMaterialReceives.PageIndex = 0;
            BindMaterialReceiveGrid();
        }

        protected void gvMaterialReceives_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMaterialReceives.PageIndex = e.NewPageIndex;
            BindMaterialReceiveGrid();
        }

        protected void btnAddLine_Click(object sender, EventArgs e)
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            if (!int.TryParse(hfItemId.Value, out var itemId) || itemId <= 0)
            {
                ShowModalMessage("Select an item from the list.");
                ShowEntryModal();
                return;
            }

            if (!decimal.TryParse(txtQuantity.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var qty)
                && !decimal.TryParse(txtQuantity.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out qty))
            {
                ShowModalMessage("Enter a valid quantity.");
                ShowEntryModal();
                return;
            }

            if (!decimal.TryParse(txtRate.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var rate)
                && !decimal.TryParse(txtRate.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out rate))
            {
                ShowModalMessage("Enter a valid rate.");
                ShowEntryModal();
                return;
            }

            var line = new MaterialReceiveTempDetail
            {
                CompanyId = companyId,
                UserId = userId,
                ItemId = itemId,
                Quantity = qty,
                Rate = rate,
                MaterialReceiveTempDetailId = long.TryParse(hfEditTempLineId.Value, out var editId) ? editId : 0
            };

            try
            {
                MaterialReceiveService.SaveTempLine(line);
                ClearLineEntry();
                BindTempGrid();
                HideModalMessage();
                ShowEntryModal(clearValidation: true);
            }
            catch (ArgumentException ex)
            {
                ShowModalMessage(ex.Message);
                ShowEntryModal();
            }
        }

        protected void btnCancelLineEdit_Click(object sender, EventArgs e)
        {
            ClearLineEntry();
            ShowEntryModal(clearValidation: true);
        }

        protected void btnSaveMRR_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                HideModalMessage();
                ShowEntryModal();
                return;
            }

            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            if (!DateTime.TryParse(txtReceiveDate.Text, out var receiveDate))
            {
                ShowModalMessage("Receive date is invalid.");
                ShowEntryModal();
                return;
            }

            DateTime? billDate = null;
            if (!string.IsNullOrWhiteSpace(txtBillDate.Text))
            {
                if (!DateTime.TryParse(txtBillDate.Text, out var parsedBill))
                {
                    ShowModalMessage("Bill date is invalid.");
                    ShowEntryModal();
                    return;
                }

                billDate = parsedBill;
            }

            int.TryParse(ddlSupplier.SelectedValue, out var supplierId);
            long.TryParse(ddlAccount.SelectedValue, out var accountId);

            var materialReceive = new EchoLogyxErp.Accounting.Data.Entities.MaterialReceive
            {
                MaterialReceiveId = long.TryParse(hfMaterialReceiveId.Value, out var id) ? id : 0,
                CompanyId = companyId,
                MRRNo = txtMRRNo.Text.Trim(),
                PoNo = txtPoNo.Text.Trim(),
                SupplierId = supplierId,
                ReceiveNo = txtReceiveNo.Text.Trim(),
                ReceiveDate = receiveDate,
                BillNo = string.IsNullOrWhiteSpace(txtBillNo.Text) ? null : txtBillNo.Text.Trim(),
                BillDate = billDate,
                AccountId = accountId,
                Remarks = string.IsNullOrWhiteSpace(txtRemarks.Text) ? null : txtRemarks.Text.Trim()
            };

            try
            {
                var savedId = MaterialReceiveService.SaveMaterialReceive(materialReceive, userId);
                hfMaterialReceiveId.Value = savedId.ToString();
                var saved = MaterialReceiveService.GetMaterialReceive(savedId, companyId);
                if (saved != null)
                {
                    txtMRRNo.Text = saved.MRRNo;
                }

                btnDeleteMRR.Visible = true;
                BindMaterialReceiveGrid();
                HideModalMessage();
                ShowMessage("Material receive saved successfully.", isError: false);
                HideEntryModal();
            }
            catch (ArgumentException ex)
            {
                ShowModalMessage(ex.Message);
                ShowEntryModal();
            }
        }

        protected void btnDeleteMRR_Click(object sender, EventArgs e)
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            if (!long.TryParse(hfMaterialReceiveId.Value, out var materialReceiveId) || materialReceiveId <= 0)
            {
                ShowModalMessage("Open a saved MRR to delete.");
                ShowEntryModal();
                return;
            }

            try
            {
                MaterialReceiveService.DeleteMaterialReceive(materialReceiveId, companyId);
                MaterialReceiveService.ClearTempLines(companyId, userId);
                BindMaterialReceiveGrid();
                ShowMessage("Material receive deleted.", isError: false);
                HideEntryModal();
            }
            catch (ArgumentException ex)
            {
                ShowModalMessage(ex.Message);
                ShowEntryModal();
            }
        }

        protected void gvMaterialReceives_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "EditMRR", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            if (!long.TryParse(e.CommandArgument?.ToString(), out var materialReceiveId) || materialReceiveId <= 0)
            {
                return;
            }
            var header = MaterialReceiveService.GetMaterialReceive(materialReceiveId, companyId);
            if (header == null)
            {
                ShowMessage("Material receive not found.", isError: true);
                return;
            }

            RefreshMasterDropdowns();

            try
            {
                MaterialReceiveService.BeginEditMaterialReceive(materialReceiveId, companyId, userId);
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
                return;
            }

            var supplierLabel = !string.IsNullOrWhiteSpace(header.SupplierName)
                ? header.SupplierName
                : string.Format(CultureInfo.InvariantCulture, "Supplier #{0}", header.SupplierId);
            EnsureDropDownValue(
                ddlSupplier,
                header.SupplierId.ToString(CultureInfo.InvariantCulture),
                supplierLabel);

            var accountLabel = UiDisplayText.FormatCodeAndName(header.AccountCode, header.AccountName)
                .Trim(' ', '-');
            if (string.IsNullOrWhiteSpace(accountLabel))
            {
                accountLabel = string.Format(CultureInfo.InvariantCulture, "Account #{0}", header.AccountId);
            }

            EnsureDropDownValue(
                ddlAccount,
                header.AccountId.ToString(CultureInfo.InvariantCulture),
                accountLabel);

            hfMaterialReceiveId.Value = header.MaterialReceiveId.ToString();
            txtMRRNo.Text = header.MRRNo;
            txtPoNo.Text = header.PoNo;
            ddlSupplier.SelectedValue = header.SupplierId.ToString(CultureInfo.InvariantCulture);
            txtReceiveNo.Text = header.ReceiveNo;
            txtReceiveDate.Text = header.ReceiveDate.ToString("yyyy-MM-dd");
            txtBillNo.Text = header.BillNo;
            txtBillDate.Text = header.BillDate?.ToString("yyyy-MM-dd");
            ddlAccount.SelectedValue = header.AccountId.ToString(CultureInfo.InvariantCulture);
            txtRemarks.Text = header.Remarks;

            BindTempGrid();
            ClearLineEntry();
            btnDeleteMRR.Visible = true;
            HideModalMessage();
            SetModalTitle(isNew: false, header.MRRNo);
            ShowEntryModal(clearValidation: true);
        }

        protected void gvTempLines_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            var index = Convert.ToInt32(e.CommandArgument);
            var tempLineId = (long)gvTempLines.DataKeys[index].Value;
            var lines = MaterialReceiveService.GetTempLines(companyId, userId).ToList();
            var line = lines.FirstOrDefault(x => x.MaterialReceiveTempDetailId == tempLineId);
            if (line == null)
            {
                ShowEntryModal();
                return;
            }

            if (string.Equals(e.CommandName, "DeleteLine", StringComparison.OrdinalIgnoreCase))
            {
                MaterialReceiveService.DeleteTempLine(tempLineId, companyId, userId);
                BindTempGrid();
                ClearLineEntry();
                ShowEntryModal(clearValidation: true);
                return;
            }

            if (string.Equals(e.CommandName, "EditLine", StringComparison.OrdinalIgnoreCase))
            {
                hfEditTempLineId.Value = line.MaterialReceiveTempDetailId.ToString();
                hfItemId.Value = line.ItemId.ToString();
                mrItemSearch.Text = UiDisplayText.FormatCodeAndName(line.ItemCode, line.ItemName);
                txtQuantity.Text = line.Quantity.ToString("G29", CultureInfo.InvariantCulture);
                txtRate.Text = line.Rate.ToString("G29", CultureInfo.InvariantCulture);
                txtLineAmount.Text = line.Amount.ToString("N3", CultureInfo.InvariantCulture);
                btnCancelLineEdit.Visible = true;
                ShowEntryModal(clearValidation: true);
            }
        }

        private void StartNewMaterialReceive()
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            hfMaterialReceiveId.Value = "0";
            txtMRRNo.Text = MaterialReceiveService.GetNextMRRNo(companyId);
            txtPoNo.Text = string.Empty;
            txtReceiveNo.Text = string.Empty;
            txtReceiveDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtBillNo.Text = string.Empty;
            txtBillDate.Text = string.Empty;
            txtRemarks.Text = string.Empty;
            MaterialReceiveService.ClearTempLines(companyId, userId);
            ClearLineEntry();
            BindTempGrid();
            HideModalMessage();
            btnDeleteMRR.Visible = false;

            if (ddlSupplier.Items.Count > 1)
            {
                ddlSupplier.SelectedIndex = 1;
            }

            if (ddlAccount.Items.Count > 1)
            {
                ddlAccount.SelectedIndex = 1;
            }
        }

        private void RefreshMasterDropdowns()
        {
            if (!TryGetCompanyIdSilent(out var companyId))
            {
                return;
            }

            BindSuppliers();
            BindInventoryAccounts(companyId);
        }

        private void BeginNewMaterialReceiveEntry()
        {
            if (!TryGetCompanyId(out _) || !TryGetUserId(out _))
            {
                return;
            }

            RefreshMasterDropdowns();
            StartNewMaterialReceive();
            SetModalTitle(isNew: true);
            HideModalMessage();
            ShowEntryModal(clearValidation: true);
        }

        private void BindSuppliers()
        {
            ddlSupplier.Items.Clear();
            ddlSupplier.Items.Add(new ListItem("Select supplier...", string.Empty));
            foreach (var supplier in SupplierService.GetSuppliers())
            {
                if (!supplier.IsActive)
                {
                    continue;
                }

                ddlSupplier.Items.Add(new ListItem(supplier.SupplierName, supplier.SupplierID.ToString()));
            }
        }

        private void BindInventoryAccounts(long companyId)
        {
            ddlAccount.Items.Clear();
            ddlAccount.Items.Add(new ListItem("Select account...", string.Empty));
            foreach (var account in MaterialReceiveService.GetInventoryAccounts(companyId))
            {
                ddlAccount.Items.Add(new ListItem(
                    UiDisplayText.FormatCodeAndName(account.AccountCode, account.AccountName),
                    account.AccountId.ToString()));
            }
        }

        private void BindMaterialReceiveGrid()
        {
            if (!TryGetCompanyIdSilent(out var companyId))
            {
                gvMaterialReceives.DataSource = null;
                gvMaterialReceives.DataBind();
                return;
            }

            DateTime? searchDate = null;
            if (DateTime.TryParse(txtSearchDate.Text, out var d))
            {
                searchDate = d.Date;
            }

            var rows = MaterialReceiveService.SearchMaterialReceives(
                companyId,
                txtSearchMRRNo.Text.Trim(),
                txtSearchReceiveNo.Text.Trim(),
                searchDate,
                txtSearchPoNo.Text.Trim(),
                null,
                1,
                50).ToList();

            gvMaterialReceives.DataSource = rows;
            gvMaterialReceives.DataBind();
        }

        private void BindTempGrid()
        {
            if (!TryGetCompanyIdSilent(out var companyId) || !TryGetUserIdSilent(out var userId))
            {
                gvTempLines.DataSource = null;
                gvTempLines.DataBind();
                lblLineTotal.Text = "0.000";
                return;
            }

            var lines = MaterialReceiveService.GetTempLines(companyId, userId).ToList();
            gvTempLines.DataSource = lines;
            gvTempLines.DataBind();
            lblLineTotal.Text = lines.Sum(x => x.Amount).ToString("N3");
        }

        private void ClearLineEntry()
        {
            hfEditTempLineId.Value = "0";
            hfItemId.Value = "0";
            mrItemSearch.Text = string.Empty;
            txtQuantity.Text = string.Empty;
            txtRate.Text = string.Empty;
            txtLineAmount.Text = "0";
            btnCancelLineEdit.Visible = false;
        }

        private void RegisterItemScript()
        {
            var items = MaterialReceiveService.GetItems()
                .Select(i => new
                {
                    id = i.ItemId,
                    code = i.ItemCode ?? string.Empty,
                    name = i.ItemName ?? string.Empty,
                    uom = i.Uom ?? string.Empty,
                    label = UiDisplayText.FormatCodeAndName(i.ItemCode, i.ItemName)
                })
                .OrderBy(i => i.code)
                .ToList();

            var json = new JavaScriptSerializer().Serialize(items);
            var script = new StringBuilder();
            script.Append("window.materialReceiveItems=");
            script.Append(json);
            script.Append(";");
            script.Append("if(window.materialReceiveItemPickerInit){window.materialReceiveItemPickerInit();}");
            ScriptManager.RegisterStartupScript(
                upMaterialReceive,
                upMaterialReceive.GetType(),
                "materialReceiveItems" + DateTime.UtcNow.Ticks,
                script.ToString(),
                true);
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

        private bool TryGetUserIdSilent(out long userId)
        {
            userId = PortalContext.CurrentUser?.UserId ?? 0;
            return userId > 0;
        }

        private static void EnsureDropDownValue(DropDownList ddl, string value, string text)
        {
            if (ddl == null || string.IsNullOrEmpty(value))
            {
                return;
            }

            if (ddl.Items.FindByValue(value) == null)
            {
                ddl.Items.Add(new ListItem(text ?? value, value));
            }
        }

        private void ShowMessage(string text, bool isError)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = isError ? "alert alert-danger d-block" : "alert alert-success d-block";
            lblMessage.Visible = true;
        }

        private void ShowModalMessage(string text)
        {
            lblModalMessage.Text = text;
            lblModalMessage.Visible = !string.IsNullOrWhiteSpace(text);
        }

        private void HideModalMessage()
        {
            lblModalMessage.Text = string.Empty;
            lblModalMessage.Visible = false;
        }

        private void SetModalTitle(bool isNew, string mrrNo = null)
        {
            lblModalTitle.Text = "Material receive";
            if (!isNew && !string.IsNullOrWhiteSpace(mrrNo))
            {
                lblModalTitle.Text = UiDisplayText.FormatTitle("Material receive", mrrNo);
            }
        }

        private void ResetEntryValidation()
        {
            foreach (BaseValidator validator in Page.Validators)
            {
                if (validator.ValidationGroup == "MaterialReceiveEntry")
                {
                    validator.IsValid = true;
                }
            }
        }

        private void ShowEntryModal(bool clearValidation = false)
        {
            if (clearValidation)
            {
                ResetEntryValidation();
            }

            var script = clearValidation
                ? "materialReceiveModalShow();materialReceiveModalResetValidation();"
                : "materialReceiveModalShow();";

            ScriptManager.RegisterStartupScript(
                upMaterialReceive,
                upMaterialReceive.GetType(),
                "showMaterialReceiveModal" + DateTime.UtcNow.Ticks,
                script,
                true);
        }

        private void HideEntryModal()
        {
            ScriptManager.RegisterStartupScript(
                upMaterialReceive,
                upMaterialReceive.GetType(),
                "hideMaterialReceiveModal",
                "materialReceiveModalHide();",
                true);
        }
    }
}