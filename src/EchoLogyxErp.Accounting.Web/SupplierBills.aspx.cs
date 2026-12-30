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
    public partial class SupplierBills : BillPreparerPage
    {
        [Inject]
        public ISupplierBillService SupplierBillService { get; set; }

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
                BindSearchSuppliers();
                BindSearchStatuses();
                if (!TryGetSessionCompanyIdSilent(out _))
                {
                    ShowMessage(NoCompanyAssignedMessage, isError: true);
                }
                else
                {
                    BindBillGrid();
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindBillGrid();
        }

        protected void btnNewBill_Click(object sender, EventArgs e)
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out _))
            {
                return;
            }

            BindEntrySuppliers();
            hfSupplierBillId.Value = "0";
            txtSupplierBillNo.Text = SupplierBillService.GetNextSupplierBillNo(companyId);
            ddlEntrySupplier.SelectedIndex = 0;
            txtBillDate.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            txtRemarks.Text = string.Empty;
            lblEntryStatus.Text = SupplierBillStatusCodes.Draft;
            lblEntryTotal.Text = "0.000";
            ClearMrrReceiveDateFilter();
            SetEntryReadOnly(false);
            BindBillableMrrGrid();
            SetModalTitle(isNew: true);
            HideModalMessage();
            ShowEntryModal(clearValidation: true);
        }

        protected void ddlEntrySupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearMrrReceiveDateFilter();
            BindBillableMrrGrid();
            UpdateEntryTotalFromGrid();
            ShowEntryModal();
        }

        protected void btnFilterMrr_Click(object sender, EventArgs e)
        {
            if (!GetMrrReceiveDateFilterForQuery(out _, out _))
            {
                ShowModalMessage("Enter valid receive from and to dates (from cannot be after to).");
                ShowEntryModal();
                return;
            }

            HideModalMessage();
            BindBillableMrrGrid();
            ShowEntryModal();
        }

        protected void btnClearMrrFilter_Click(object sender, EventArgs e)
        {
            ClearMrrReceiveDateFilter();
            HideModalMessage();
            BindBillableMrrGrid();
            ShowEntryModal();
        }

        protected void gvBills_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "OpenBill", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (!TryGetCompanyId(out var companyId))
            {
                return;
            }

            var index = Convert.ToInt32(e.CommandArgument);
            if (index < 0 || index >= gvBills.Rows.Count)
            {
                return;
            }

            var billId = Convert.ToInt64(gvBills.DataKeys[index].Value);
            OpenBillForEdit(billId, companyId);
        }

        protected void chkSelectMrr_CheckedChanged(object sender, EventArgs e)
        {
            UpdateEntryTotalFromGrid();
            ShowEntryModal();
        }

        protected void gvBillableMrr_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
            {
                return;
            }

            var item = e.Row.DataItem as BillableMaterialReceiveListItem;
            var chk = e.Row.FindControl("chkSelectMrr") as CheckBox;
            if (item != null && chk != null)
            {
                chk.Checked = item.IsSelected;
                chk.Enabled = !IsEntryReadOnly();
            }
        }

        protected void btnSaveDraft_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowEntryModal();
                return;
            }

            try
            {
                var billId = SaveBillFromForm();
                ShowMessage("Bill saved as draft.", isError: false);
                BindBillGrid();
                if (!TryGetCompanyId(out var companyId))
                {
                    return;
                }

                OpenBillForEdit(billId, companyId);
            }
            catch (ArgumentException ex)
            {
                ShowModalMessage(ex.Message);
                ShowEntryModal();
            }
        }

        protected void btnSubmitBill_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowEntryModal();
                return;
            }

            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            try
            {
                var billId = SaveBillFromForm();
                SupplierBillService.Submit(billId, companyId, userId);
                HideEntryModal();
                ShowMessage("Bill submitted for verification.", isError: false);
                BindBillGrid();
            }
            catch (ArgumentException ex)
            {
                ShowModalMessage(ex.Message);
                ShowEntryModal();
            }
        }

        private long SaveBillFromForm()
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                throw new ArgumentException("Session or company is invalid.");
            }

            if (!int.TryParse(ddlEntrySupplier.SelectedValue, out var supplierId) || supplierId <= 0)
            {
                throw new ArgumentException("Supplier is required.");
            }

            if (!DateTime.TryParse(txtBillDate.Text, out var billDate))
            {
                throw new ArgumentException("Enter a valid bill date.");
            }

            var ids = GetSelectedMaterialReceiveIds();
            long? billId = null;
            if (long.TryParse(hfSupplierBillId.Value, out var existingId) && existingId > 0)
            {
                billId = existingId;
            }

            return SupplierBillService.SaveDraft(
                billId,
                companyId,
                userId,
                supplierId,
                billDate.Date,
                txtRemarks.Text.Trim(),
                ids);
        }

        private void OpenBillForEdit(long billId, long companyId)
        {
            var bill = SupplierBillService.GetSupplierBill(billId, companyId);
            if (bill == null)
            {
                ShowMessage("Supplier bill not found.", isError: true);
                return;
            }

            BindEntrySuppliers();
            hfSupplierBillId.Value = bill.SupplierBillId.ToString();
            txtSupplierBillNo.Text = bill.SupplierBillNo;
            EnsureDropDownValue(ddlEntrySupplier, bill.SupplierId.ToString(), bill.SupplierName);
            ddlEntrySupplier.SelectedValue = bill.SupplierId.ToString();
            txtBillDate.Text = bill.BillDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            txtRemarks.Text = bill.Remarks ?? string.Empty;
            lblEntryStatus.Text = bill.Status ?? SupplierBillStatusCodes.Draft;

            var editable = IsEditableStatus(bill.Status);
            SetEntryReadOnly(!editable);
            BindBillableMrrGrid();
            lblEntryTotal.Text = bill.TotalAmount.ToString("N3");
            SetModalTitle(isNew: false, bill.SupplierBillNo);
            HideModalMessage();
            ShowEntryModal(clearValidation: true);
        }

        private void BindBillGrid()
        {
            if (!TryGetCompanyIdSilent(out var companyId))
            {
                gvBills.DataSource = null;
                gvBills.DataBind();
                return;
            }

            int? supplierId = null;
            if (int.TryParse(ddlSearchSupplier.SelectedValue, out var sid) && sid > 0)
            {
                supplierId = sid;
            }

            DateTime? searchDate = null;
            if (DateTime.TryParse(txtSearchDate.Text, out var d))
            {
                searchDate = d.Date;
            }

            var status = ddlSearchStatus.SelectedValue;
            if (string.IsNullOrEmpty(status))
            {
                status = null;
            }

            gvBills.DataSource = SupplierBillService.SearchSupplierBills(
                companyId,
                txtSearchBillNo.Text.Trim(),
                supplierId,
                status,
                searchDate,
                1,
                50).ToList();
            gvBills.DataBind();
        }

        private void BindBillableMrrGrid()
        {
            if (!TryGetCompanyIdSilent(out var companyId))
            {
                gvBillableMrr.DataSource = null;
                gvBillableMrr.DataBind();
                return;
            }

            if (!int.TryParse(ddlEntrySupplier.SelectedValue, out var supplierId) || supplierId <= 0)
            {
                gvBillableMrr.DataSource = null;
                gvBillableMrr.DataBind();
                return;
            }

            long? billId = null;
            if (long.TryParse(hfSupplierBillId.Value, out var id) && id > 0)
            {
                billId = id;
            }

            DateTime? receiveFrom = null;
            DateTime? receiveTo = null;
            if (!GetMrrReceiveDateFilterForQuery(out receiveFrom, out receiveTo))
            {
                receiveFrom = null;
                receiveTo = null;
            }

            gvBillableMrr.DataSource = SupplierBillService
                .GetBillableMaterialReceives(companyId, supplierId, billId, receiveFrom, receiveTo)
                .ToList();
            gvBillableMrr.DataBind();
            UpdateEntryTotalFromGrid();
        }

        private IList<long> GetSelectedMaterialReceiveIds()
        {
            var ids = new List<long>();
            foreach (GridViewRow row in gvBillableMrr.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow)
                {
                    continue;
                }

                var chk = row.FindControl("chkSelectMrr") as CheckBox;
                if (chk != null && chk.Checked)
                {
                    ids.Add(Convert.ToInt64(gvBillableMrr.DataKeys[row.RowIndex].Value));
                }
            }

            return ids;
        }

        private void UpdateEntryTotalFromGrid()
        {
            if (!TryGetCompanyIdSilent(out var companyId)
                || !int.TryParse(ddlEntrySupplier.SelectedValue, out var supplierId)
                || supplierId <= 0)
            {
                lblEntryTotal.Text = "0.000";
                return;
            }

            long? billId = null;
            if (long.TryParse(hfSupplierBillId.Value, out var id) && id > 0)
            {
                billId = id;
            }

            DateTime? receiveFrom = null;
            DateTime? receiveTo = null;
            if (!GetMrrReceiveDateFilterForQuery(out receiveFrom, out receiveTo))
            {
                receiveFrom = null;
                receiveTo = null;
            }

            var lookup = SupplierBillService
                .GetBillableMaterialReceives(companyId, supplierId, billId, receiveFrom, receiveTo)
                .ToDictionary(x => x.MaterialReceiveId, x => x.LineTotal);

            decimal total = 0;
            foreach (GridViewRow row in gvBillableMrr.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow)
                {
                    continue;
                }

                var chk = row.FindControl("chkSelectMrr") as CheckBox;
                if (chk == null || !chk.Checked)
                {
                    continue;
                }

                var key = Convert.ToInt64(gvBillableMrr.DataKeys[row.RowIndex].Value);
                if (lookup.TryGetValue(key, out var amt))
                {
                    total += amt;
                }
            }

            lblEntryTotal.Text = total.ToString("N3");
        }

        private void BindSearchSuppliers()
        {
            ddlSearchSupplier.Items.Clear();
            ddlSearchSupplier.Items.Add(new ListItem("All suppliers", string.Empty));
            foreach (var supplier in SupplierService.GetSuppliers())
            {
                if (!supplier.IsActive)
                {
                    continue;
                }

                ddlSearchSupplier.Items.Add(new ListItem(supplier.SupplierName, supplier.SupplierID.ToString()));
            }
        }

        private void BindSearchStatuses()
        {
            ddlSearchStatus.Items.Clear();
            ddlSearchStatus.Items.Add(new ListItem("All statuses", string.Empty));
            ddlSearchStatus.Items.Add(new ListItem(SupplierBillStatusCodes.Draft, SupplierBillStatusCodes.Draft));
            ddlSearchStatus.Items.Add(new ListItem(SupplierBillStatusCodes.Submitted, SupplierBillStatusCodes.Submitted));
            ddlSearchStatus.Items.Add(new ListItem(SupplierBillStatusCodes.Accepted, SupplierBillStatusCodes.Accepted));
            ddlSearchStatus.Items.Add(new ListItem(SupplierBillStatusCodes.Rejected, SupplierBillStatusCodes.Rejected));
            ddlSearchStatus.Items.Add(new ListItem(SupplierBillStatusCodes.Returned, SupplierBillStatusCodes.Returned));
        }

        private void BindEntrySuppliers()
        {
            ddlEntrySupplier.Items.Clear();
            ddlEntrySupplier.Items.Add(new ListItem("Select supplier...", string.Empty));
            foreach (var supplier in SupplierService.GetSuppliers())
            {
                if (!supplier.IsActive)
                {
                    continue;
                }

                ddlEntrySupplier.Items.Add(new ListItem(supplier.SupplierName, supplier.SupplierID.ToString()));
            }
        }

        private bool IsEntryReadOnly()
        {
            return ViewState["EntryReadOnly"] as bool? ?? false;
        }

        private void SetEntryReadOnly(bool readOnly)
        {
            ViewState["EntryReadOnly"] = readOnly;
            ddlEntrySupplier.Enabled = !readOnly;
            txtBillDate.ReadOnly = readOnly;
            txtRemarks.ReadOnly = readOnly;
            txtMrrReceiveFrom.ReadOnly = readOnly;
            txtMrrReceiveTo.ReadOnly = readOnly;
            btnFilterMrr.Enabled = !readOnly;
            btnClearMrrFilter.Enabled = !readOnly;
            btnSaveDraft.Visible = !readOnly;
            btnSubmitBill.Visible = !readOnly;
        }

        private void ClearMrrReceiveDateFilter()
        {
            txtMrrReceiveFrom.Text = string.Empty;
            txtMrrReceiveTo.Text = string.Empty;
        }

        private bool GetMrrReceiveDateFilterForQuery(out DateTime? receiveFrom, out DateTime? receiveTo)
        {
            receiveFrom = null;
            receiveTo = null;

            if (!string.IsNullOrWhiteSpace(txtMrrReceiveFrom.Text))
            {
                if (!DateTime.TryParse(txtMrrReceiveFrom.Text, out var fromDate))
                {
                    return false;
                }

                receiveFrom = fromDate.Date;
            }

            if (!string.IsNullOrWhiteSpace(txtMrrReceiveTo.Text))
            {
                if (!DateTime.TryParse(txtMrrReceiveTo.Text, out var toDate))
                {
                    return false;
                }

                receiveTo = toDate.Date;
            }

            if (receiveFrom.HasValue && receiveTo.HasValue && receiveFrom.Value > receiveTo.Value)
            {
                return false;
            }

            return true;
        }

        private static bool IsEditableStatus(string status)
        {
            return string.Equals(status, SupplierBillStatusCodes.Draft, StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, SupplierBillStatusCodes.Returned, StringComparison.OrdinalIgnoreCase);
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

        private void SetModalTitle(bool isNew, string billNo = null)
        {
            lblModalTitle.Text = "Supplier bill";
            if (!isNew && !string.IsNullOrWhiteSpace(billNo))
            {
                lblModalTitle.Text = UiDisplayText.FormatTitle("Supplier bill", billNo);
            }
        }

        private void ShowEntryModal(bool clearValidation = false)
        {
            if (clearValidation)
            {
                foreach (BaseValidator validator in Page.Validators)
                {
                    if (validator.ValidationGroup == "SupplierBillEntry")
                    {
                        validator.IsValid = true;
                    }
                }
            }

            var script = clearValidation
                ? "supplierBillModalShow();supplierBillModalResetValidation();"
                : "supplierBillModalShow();";

            ScriptManager.RegisterStartupScript(
                upSupplierBills,
                upSupplierBills.GetType(),
                "showSupplierBillModal" + DateTime.UtcNow.Ticks,
                script,
                true);
        }

        private void HideEntryModal()
        {
            ScriptManager.RegisterStartupScript(
                upSupplierBills,
                upSupplierBills.GetType(),
                "hideSupplierBillModal",
                "supplierBillModalHide();",
                true);
        }
    }
}