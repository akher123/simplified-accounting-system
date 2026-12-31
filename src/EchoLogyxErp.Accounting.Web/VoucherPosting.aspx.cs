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
using EchoLogyxErp.Accounting.Shared.Models;
using EchoLogyxErp.Accounting.Web.App_Start;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class VoucherPosting : SecurePage
    {
        private const string PendingBillsViewStateKey = "PendingBills";

        [Inject]
        public IVoucherPostingService VoucherPostingService { get; set; }

        [Inject]
        public IVoucherTypeService VoucherTypeService { get; set; }

        [Inject]
        public IVoucherTypePaymentModeService VoucherTypePaymentModeService { get; set; }

        [Inject]
        public IPaymentModeService PaymentModeService { get; set; }

        [Inject]
        public ICostCenterService CostCenterService { get; set; }

        [Inject]
        public ICurrencyService CurrencyService { get; set; }

        [Inject]
        public IChartOfAccountService ChartOfAccountService { get; set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            NinjectWebCommon.Kernel.Inject(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindVoucherTypes();
                if (!TryGetSessionCompanyIdSilent(out _))
                {
                    ShowMessage(NoCompanyAssignedMessage, isError: true);
                    return;
                }

                BindVoucherGrid();
            }
        }

        protected void btnNewVoucher_Click(object sender, EventArgs e)
        {
            if (!TryGetCompanyId(out _) || !TryGetUserId(out _))
            {
                return;
            }

            RefreshCompanyScopedLists();
            StartNewVoucher();
            SetModalTitle(isNew: true);
            ShowEntryModal();
        }

        protected void ddlCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyCurrencyExchangeRate();
            ShowEntryModal();
        }

        protected void ddlVoucherType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindPaymentModes();
            RefreshTypePanels();
            ShowEntryModal();
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            StartNewVoucher();
            SetModalTitle(isNew: true);
            ShowEntryModal();
        }

        protected void btnAddLine_Click(object sender, EventArgs e)
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            if (!long.TryParse(ddlVoucherType.SelectedValue, out var voucherTypeId) || voucherTypeId <= 0)
            {
                ShowMessage("Select a voucher type before adding lines.", isError: true);
                ShowEntryModal();
                return;
            }

            if (!TryParseLineInputs(out var line))
            {
                ShowEntryModal();
                return;
            }

            line.CompanyId = companyId;
            line.UserId = userId;
            line.VoucherTypeId = voucherTypeId;
            line.VoucherTempLineId = long.TryParse(hfEditTempLineId.Value, out var editId) ? editId : 0;

            try
            {
                var typeCode = GetSelectedTypeCode();
                VoucherPostingService.SaveTempLine(line, typeCode);
                ClearLineEntry();
                BindTempGrid();
                ShowMessage("Line saved.", isError: false);
                ShowEntryModal();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
                ShowEntryModal();
            }
        }

        protected void btnCancelLineEdit_Click(object sender, EventArgs e)
        {
            ClearLineEntry();
            ShowEntryModal();
        }

        protected void btnSaveVoucher_Click(object sender, EventArgs e)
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

            if (!long.TryParse(ddlVoucherType.SelectedValue, out var voucherTypeId) || voucherTypeId <= 0)
            {
                ShowMessage("Voucher type is required.", isError: true);
                ShowEntryModal();
                return;
            }

            if (!DateTime.TryParse(txtPostDate.Text, out var postDate))
            {
                ShowMessage("Post date is invalid.", isError: true);
                ShowEntryModal();
                return;
            }

            DateTime? chequeDate = null;
            if (!string.IsNullOrWhiteSpace(txtChequeDate.Text))
            {
                if (!DateTime.TryParse(txtChequeDate.Text, out var parsedCheque))
                {
                    ShowMessage("Cheque date is invalid.", isError: true);
                    ShowEntryModal();
                    return;
                }

                chequeDate = parsedCheque;
            }

            long? paymentModeId = null;
            if (long.TryParse(ddlPaymentMode.SelectedValue, out var pmId) && pmId > 0)
            {
                paymentModeId = pmId;
            }

            var voucher = new Voucher
            {
                VoucherId = long.TryParse(hfVoucherId.Value, out var vid) ? vid : 0,
                CompanyId = companyId,
                VoucherTypeId = voucherTypeId,
                PaymentModeId = paymentModeId,
                PostNo = txtPostNo.Text.Trim(),
                PostDate = postDate,
                VoucherNo = txtVoucherNo.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                ReferenceNo = txtReferenceNo.Text.Trim(),
                DinNo = txtDinNo.Text.Trim(),
                ChequeNo = txtChequeNo.Text.Trim(),
                ChequeDate = chequeDate,
                PayType = pnlCheque.Visible ? ddlPayType.SelectedValue : null,
                AccountName = pnlCheque.Visible ? txtAccountName.Text.Trim() : null,
                VoucherStatus = VoucherStatusCodes.Submitted
            };

            try
            {
                var savedId = VoucherPostingService.SaveVoucher(voucher, userId);
                hfVoucherId.Value = savedId.ToString();
                ShowMessage("Voucher saved successfully.", isError: false);
                BindVoucherGrid();
                HideEntryModal();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
                ShowEntryModal();
            }
        }

        protected void btnDeleteVoucher_Click(object sender, EventArgs e)
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            if (!long.TryParse(hfVoucherId.Value, out var voucherId) || voucherId <= 0)
            {
                ShowMessage("Open a saved voucher to delete.", isError: true);
                ShowEntryModal();
                return;
            }

            try
            {
                VoucherPostingService.DeleteVoucher(voucherId, companyId);
                VoucherPostingService.ClearTempLines(companyId, userId);
                BindVoucherGrid();
                ShowMessage("Voucher deleted.", isError: false);
                HideEntryModal();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
                ShowEntryModal();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvVouchers.PageIndex = 0;
            BindVoucherGrid();
        }

        protected void gvVouchers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvVouchers.PageIndex = e.NewPageIndex;
            BindVoucherGrid();
        }

        protected void btnLoadPendingBills_Click(object sender, EventArgs e)
        {
            if (!TryGetCompanyId(out var companyId))
            {
                return;
            }

            if (!long.TryParse(ddlAccount.SelectedValue, out var accountId) || accountId <= 0)
            {
                ShowMessage("Select an account first.", isError: true);
                ShowEntryModal();
                return;
            }

            var bills = VoucherPostingService.GetPendingBills(companyId, accountId, null, null).ToList();
            ViewState[PendingBillsViewStateKey] = bills;
            gvPendingBills.DataSource = bills;
            gvPendingBills.DataBind();
            ScriptManager.RegisterStartupScript(
                upVoucherPosting,
                upVoucherPosting.GetType(),
                "showPendingBillsModal",
                "pendingBillsModalShow();",
                true);
            ShowEntryModal();
        }

        protected void btnClosePending_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(
                upVoucherPosting,
                upVoucherPosting.GetType(),
                "hidePendingBillsModal",
                "pendingBillsModalHide();",
                true);
            ShowEntryModal();
        }

        protected void gvPendingBills_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "SelectBill", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var bills = ViewState[PendingBillsViewStateKey] as List<PendingBillListItem>;
            if (bills == null)
            {
                return;
            }

            var index = Convert.ToInt32(e.CommandArgument);
            if (index < 0 || index >= gvPendingBills.Rows.Count)
            {
                return;
            }

            var key = gvPendingBills.DataKeys[index]?.Value as string;
            var bill = bills.FirstOrDefault(b => string.Equals(b.BillKey, key, StringComparison.Ordinal));
            if (bill == null)
            {
                return;
            }

            hfBillReferenceNo.Value = bill.BillReferenceNo;
            hfBillDetailNo.Value = bill.BillDetailNo;
            hfBillKey.Value = bill.BillKey;
            txtBillNo.Text = bill.BillNo;
            txtBillAmount.Text = bill.FinalAmount.ToString("N3", CultureInfo.InvariantCulture);
            txtDebit.Text = bill.FinalAmount.ToString("0.##", CultureInfo.InvariantCulture);
            txtCredit.Text = string.Empty;
            UpdateLineValueFromInputs();
            ScriptManager.RegisterStartupScript(
                upVoucherPosting,
                upVoucherPosting.GetType(),
                "hidePendingAfterSelect",
                "pendingBillsModalHide();",
                true);
            ShowEntryModal();
        }

        protected void gvTempLines_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            var index = Convert.ToInt32(e.CommandArgument);
            var tempLineId = (long)gvTempLines.DataKeys[index].Value;

            if (string.Equals(e.CommandName, "DeleteLine", StringComparison.OrdinalIgnoreCase))
            {
                VoucherPostingService.DeleteTempLine(tempLineId, companyId, userId);
                ClearLineEntry();
                BindTempGrid();
                ShowEntryModal();
                return;
            }

            if (string.Equals(e.CommandName, "EditLine", StringComparison.OrdinalIgnoreCase))
            {
                var line = VoucherPostingService.GetTempLines(companyId, userId).FirstOrDefault(x => x.VoucherTempLineId == tempLineId);
                if (line == null)
                {
                    return;
                }

                hfEditTempLineId.Value = line.VoucherTempLineId.ToString();
                ddlAccount.SelectedValue = line.AccountId.ToString();
                ddlCostCenter.SelectedValue = line.CostCenterId.ToString();
                if (line.CurrencyId.HasValue && ddlCurrency.Items.FindByValue(line.CurrencyId.Value.ToString()) != null)
                {
                    ddlCurrency.SelectedValue = line.CurrencyId.Value.ToString();
                    ApplyCurrencyExchangeRate();
                }
                else
                {
                    SelectDefaultCurrency();
                }

                txtExchangeRate.Text = (line.ExchangeRate ?? 1m).ToString(CultureInfo.InvariantCulture);
                txtDebit.Text = line.DebitAmount > 0 ? line.DebitAmount.ToString("0.##", CultureInfo.InvariantCulture) : string.Empty;
                txtCredit.Text = line.CreditAmount > 0 ? line.CreditAmount.ToString("0.##", CultureInfo.InvariantCulture) : string.Empty;
                txtLineDescription.Text = line.Description;
                hfBillReferenceNo.Value = line.BillReferenceNo ?? string.Empty;
                hfBillDetailNo.Value = line.BillDetailNo ?? string.Empty;
                hfBillKey.Value = line.BillKey ?? string.Empty;
                if (VoucherPostingService.IsBillVoucherType(GetSelectedTypeCode()))
                {
                    txtBillNoManual.Text = line.BillNo;
                }
                else
                {
                    txtBillNo.Text = line.BillNo;
                }

                btnCancelLineEdit.Visible = true;
                UpdateLineValueFromInputs();
                ShowEntryModal();
            }
        }

        protected void gvVouchers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "EditVoucher", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            if (!long.TryParse(e.CommandArgument?.ToString(), out var voucherId) || voucherId <= 0)
            {
                return;
            }
            var voucher = VoucherPostingService.GetVoucher(voucherId);
            if (voucher == null || voucher.CompanyId != companyId)
            {
                ShowMessage("Voucher not found.", isError: true);
                return;
            }

            if (string.Equals(voucher.VoucherStatus, VoucherStatusCodes.Approved, StringComparison.OrdinalIgnoreCase))
            {
                ShowMessage("Approved vouchers cannot be edited.", isError: true);
                return;
            }

            RefreshCompanyScopedLists();

            try
            {
                VoucherPostingService.BeginEditVoucher(voucherId, companyId, userId);
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
                return;
            }

            hfVoucherId.Value = voucher.VoucherId.ToString();
            txtPostNo.Text = voucher.PostNo;
            txtPostDate.Text = voucher.PostDate.ToString("yyyy-MM-dd");
            ddlVoucherType.SelectedValue = voucher.VoucherTypeId.ToString();
            BindPaymentModes();
            if (voucher.PaymentModeId.HasValue)
            {
                ddlPaymentMode.SelectedValue = voucher.PaymentModeId.Value.ToString();
            }

            txtVoucherNo.Text = voucher.VoucherNo;
            txtDescription.Text = voucher.Description;
            txtReferenceNo.Text = voucher.ReferenceNo;
            txtDinNo.Text = voucher.DinNo;
            txtChequeNo.Text = voucher.ChequeNo;
            txtChequeDate.Text = voucher.ChequeDate?.ToString("yyyy-MM-dd");
            if (!string.IsNullOrEmpty(voucher.PayType))
            {
                ddlPayType.SelectedValue = voucher.PayType;
            }

            txtAccountName.Text = voucher.AccountName;
            RefreshTypePanels();
            BindTempGrid();
            ClearLineEntry();
            SetModalTitle(isNew: false, voucher.PostNo);
            ApplyVoucherWorkflowState(voucher);
            ShowEntryModal();
        }

        private void StartNewVoucher()
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            hfVoucherId.Value = "0";
            txtPostNo.Text = VoucherPostingService.GetNextPostNo(companyId);
            txtPostDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtVoucherNo.Text = string.Empty;
            txtDescription.Text = string.Empty;
            txtReferenceNo.Text = string.Empty;
            txtDinNo.Text = string.Empty;
            txtChequeNo.Text = string.Empty;
            txtChequeDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtAccountName.Text = string.Empty;
            VoucherPostingService.ClearTempLines(companyId, userId);
            ClearLineEntry();
            BindPaymentModes();
            RefreshTypePanels();
            BindTempGrid();
            UpdateDeleteVoucherVisibility();
            UpdateLineValueFromInputs();
            ApplyVoucherWorkflowState(null);
        }

        private void RefreshCompanyScopedLists()
        {
            BindAccounts();
            BindCostCenters();
            BindCurrencies();
            BindPaymentModes();
            RefreshTypePanels();
        }

        private void BindVoucherTypes()
        {
            ddlVoucherType.Items.Clear();
            ddlVoucherType.Items.Add(new ListItem("-- Select type --", string.Empty));
            foreach (var vt in VoucherTypeService.GetVoucherTypes())
            {
                ddlVoucherType.Items.Add(new ListItem(
                    UiDisplayText.FormatCodeAndName(vt.TypeCode, vt.TypeName),
                    vt.VoucherTypeId.ToString()));
            }
        }

        private void BindCurrencies()
        {
            var selected = ddlCurrency.SelectedValue;
            ddlCurrency.Items.Clear();
            if (!TryGetCompanyIdSilent(out var companyId))
            {
                return;
            }

            foreach (var currency in CurrencyService.GetCurrencies(companyId))
            {
                ddlCurrency.Items.Add(new ListItem(currency.CurrencyCode, currency.CurrencyId.ToString()));
            }

            if (!string.IsNullOrEmpty(selected) && ddlCurrency.Items.FindByValue(selected) != null)
            {
                ddlCurrency.SelectedValue = selected;
            }
            else
            {
                SelectDefaultCurrency();
            }
        }

        private void BindAccounts()
        {
            ddlAccount.Items.Clear();
            ddlAccount.Items.Add(new ListItem("-- Select account --", string.Empty));
            if (!TryGetCompanyId(out var companyId))
            {
                return;
            }

            foreach (var account in ChartOfAccountService.GetGlAccounts(companyId))
            {
                ddlAccount.Items.Add(new ListItem(
                    UiDisplayText.FormatCodeAndName(account.AccountCode, account.AccountName),
                    account.AccountId.ToString()));
            }
        }

        private void BindCostCenters()
        {
            ddlCostCenter.Items.Clear();
            ddlCostCenter.Items.Add(new ListItem("-- Select cost center --", string.Empty));
            if (!TryGetCompanyId(out var companyId))
            {
                return;
            }

            foreach (var cc in CostCenterService.GetCostCenters(companyId))
            {
                ddlCostCenter.Items.Add(new ListItem(cc.CostCenterName, cc.CostCenterId.ToString()));
            }

            TrySelectDefaultCostCenter();
        }

        private void BindPaymentModes()
        {
            ddlPaymentMode.Items.Clear();
            ddlPaymentMode.Items.Add(new ListItem("-- None --", string.Empty));
            if (!TryGetCompanyId(out var companyId))
            {
                return;
            }

            if (!long.TryParse(ddlVoucherType.SelectedValue, out var voucherTypeId) || voucherTypeId <= 0)
            {
                return;
            }

            var mappedIds = VoucherTypePaymentModeService.GetMappedPaymentModeIds(companyId, voucherTypeId).ToHashSet();
            foreach (var mode in PaymentModeService.GetPaymentModes(companyId))
            {
                if (mappedIds.Count > 0 && !mappedIds.Contains(mode.PaymentModeId))
                {
                    continue;
                }

                ddlPaymentMode.Items.Add(new ListItem(mode.ModeName, mode.PaymentModeId.ToString()));
            }
        }

        private void BindTempGrid()
        {
            if (!TryGetCompanyId(out var companyId) || !TryGetUserId(out var userId))
            {
                return;
            }

            var lines = VoucherPostingService.GetTempLines(companyId, userId).ToList();
            gvTempLines.DataSource = lines;
            gvTempLines.DataBind();

            var balance = VoucherPostingService.ComputeTempBalance(lines);
            lblDebitTotal.Text = balance.DebitTotal.ToString("N3");
            lblCreditTotal.Text = balance.CreditTotal.ToString("N3");
            lblBalanceStatus.Text = balance.IsBalanced ? "Balanced" : "Out of balance";
            lblBalanceStatus.CssClass = balance.IsBalanced ? "vp-chip vp-balance-ok" : "vp-chip vp-balance-bad";
            btnSaveVoucher.Enabled = balance.IsBalanced;
        }

        private void BindVoucherGrid()
        {
            if (!TryGetCompanyIdSilent(out var companyId))
            {
                gvVouchers.DataSource = null;
                gvVouchers.DataBind();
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
                null,
                1,
                50).ToList();

            gvVouchers.DataSource = rows;
            gvVouchers.DataBind();
        }

        private void RefreshTypePanels()
        {
            var typeCode = GetSelectedTypeCode();
            var isBillVoucher = VoucherPostingService.IsBillVoucherType(typeCode);
            var isCheque = VoucherPostingService.IsChequeVoucherType(typeCode);
            var hasType = !string.IsNullOrEmpty(typeCode);

            pnlCheque.Visible = isCheque;
            pnlPaymentMode.Visible = isCheque || isBillVoucher;
            pnlSelectBill.Visible = hasType && !isBillVoucher;
            pnlBillNoManual.Visible = isBillVoucher;
            pnlBillPaymentFields.Visible = pnlSelectBill.Visible;
            pnlBillAmount.Visible = pnlSelectBill.Visible;

            if (isBillVoucher && string.IsNullOrWhiteSpace(hfBillReferenceNo.Value) && !string.IsNullOrWhiteSpace(txtPostNo.Text))
            {
                hfBillReferenceNo.Value = txtPostNo.Text;
            }
        }

        private string GetSelectedTypeCode()
        {
            if (!long.TryParse(ddlVoucherType.SelectedValue, out var id) || id <= 0)
            {
                return string.Empty;
            }

            var vt = VoucherTypeService.GetVoucherTypeById(id);
            return vt?.TypeCode ?? string.Empty;
        }

        private bool TryParseLineInputs(out VoucherTempLine line)
        {
            line = new VoucherTempLine();
            if (!long.TryParse(ddlAccount.SelectedValue, out var accountId) || accountId <= 0)
            {
                ShowMessage("Account is required.", isError: true);
                return false;
            }

            if (!long.TryParse(ddlCostCenter.SelectedValue, out var costCenterId) || costCenterId <= 0)
            {
                ShowMessage("Cost center is required.", isError: true);
                return false;
            }

            if (!decimal.TryParse(string.IsNullOrWhiteSpace(txtDebit.Text) ? "0" : txtDebit.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var debit))
            {
                ShowMessage("Debit amount is invalid.", isError: true);
                return false;
            }

            if (!decimal.TryParse(string.IsNullOrWhiteSpace(txtCredit.Text) ? "0" : txtCredit.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var credit))
            {
                ShowMessage("Credit amount is invalid.", isError: true);
                return false;
            }

            long? currencyId = null;
            if (long.TryParse(ddlCurrency.SelectedValue, out var cid) && cid > 0)
            {
                currencyId = cid;
            }

            if (!currencyId.HasValue)
            {
                if (!TryGetCompanyIdSilent(out var companyId))
                {
                    return false;
                }

                var bdt = GetBdtCurrency(companyId);
                if (bdt == null)
                {
                    ShowMessage("Currency is required. Add BDT in Currencies (Master setup).", isError: true);
                    return false;
                }

                currencyId = bdt.CurrencyId;
            }

            if (!decimal.TryParse(txtExchangeRate.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsedRate) || parsedRate <= 0)
            {
                ShowMessage("Exchange rate must be greater than zero.", isError: true);
                return false;
            }

            var rate = (decimal?)parsedRate;

            line.AccountId = accountId;
            line.CostCenterId = costCenterId;
            line.CurrencyId = currencyId;
            line.DebitAmount = debit;
            line.CreditAmount = credit;
            line.Description = txtLineDescription.Text.Trim();
            line.ExchangeRate = rate;
            line.BillNo = GetCurrentBillNo();
            line.BillReferenceNo = hfBillReferenceNo.Value?.Trim();
            line.BillDetailNo = hfBillDetailNo.Value?.Trim();
            line.BillKey = hfBillKey.Value?.Trim();
            return true;
        }

        private string GetCurrentBillNo()
        {
            if (VoucherPostingService.IsBillVoucherType(GetSelectedTypeCode()))
            {
                return txtBillNoManual.Text.Trim();
            }

            return txtBillNo.Text.Trim();
        }

        private void UpdateLineValueFromInputs()
        {
            if (!decimal.TryParse(string.IsNullOrWhiteSpace(txtDebit.Text) ? "0" : txtDebit.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var debit))
            {
                debit = 0;
            }

            if (!decimal.TryParse(string.IsNullOrWhiteSpace(txtCredit.Text) ? "0" : txtCredit.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var credit))
            {
                credit = 0;
            }

            if (!decimal.TryParse(txtExchangeRate.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var rate) || rate <= 0)
            {
                rate = 1;
            }

            var amt = Math.Max(debit, credit);
            txtLineValue.Text = (amt * rate).ToString("N3", CultureInfo.InvariantCulture);
        }

        private void ClearLineEntry()
        {
            hfEditTempLineId.Value = "0";
            ddlAccount.SelectedIndex = 0;
            ddlCostCenter.SelectedIndex = 0;
            TrySelectDefaultCostCenter();
            SelectDefaultCurrency();
            txtDebit.Text = string.Empty;
            txtCredit.Text = string.Empty;
            txtLineDescription.Text = string.Empty;
            txtBillNo.Text = string.Empty;
            txtBillNoManual.Text = string.Empty;
            txtBillAmount.Text = "0";
            hfBillReferenceNo.Value = string.Empty;
            hfBillDetailNo.Value = string.Empty;
            hfBillKey.Value = string.Empty;
            txtLineValue.Text = "0";
            btnCancelLineEdit.Visible = false;
            RefreshTypePanels();
            UpdateLineValueFromInputs();
        }

        private void UpdateDeleteVoucherVisibility()
        {
            btnDeleteVoucher.Visible = long.TryParse(hfVoucherId.Value, out var id) && id > 0;
        }

        private void ApplyVoucherWorkflowState(Data.Entities.Voucher voucher)
        {
            var isNew = voucher == null || voucher.VoucherId <= 0;
            if (isNew)
            {
                pnlWorkflowStatus.Visible = false;
                lblRejectionReason.Visible = false;
                btnAddLine.Enabled = true;
                ddlVoucherType.Enabled = true;
                return;
            }

            var status = voucher.VoucherStatus ?? VoucherStatusCodes.Submitted;
            pnlWorkflowStatus.Visible = true;
            lblVoucherStatus.Text = status;

            var hasRejection = string.Equals(status, VoucherStatusCodes.Rejected, StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(voucher.RejectionReason);
            lblRejectionReason.Visible = hasRejection;
            lblRejectionReason.Text = hasRejection
                ? "Rejection reason: " + voucher.RejectionReason
                : string.Empty;

            var canEdit = !string.Equals(status, VoucherStatusCodes.Approved, StringComparison.OrdinalIgnoreCase);
            btnAddLine.Enabled = canEdit;
            btnDeleteVoucher.Enabled = canEdit;
            ddlVoucherType.Enabled = canEdit;
            txtVoucherNo.Enabled = canEdit;
            txtPostDate.Enabled = canEdit;
            txtDescription.Enabled = canEdit;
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

        private void SetModalTitle(bool isNew, string postNo = null)
        {
            lblModalTitle.Text = "Voucher Entry";
            if (!isNew && !string.IsNullOrWhiteSpace(postNo))
            {
                lblModalTitle.Text = UiDisplayText.FormatTitle("Voucher Entry", postNo);
            }
        }

        private void ShowEntryModal()
        {
            ScriptManager.RegisterStartupScript(
                upVoucherPosting,
                upVoucherPosting.GetType(),
                "showVoucherEntryModal",
                "voucherPostingModalShow();",
                true);
        }

        private void HideEntryModal()
        {
            ScriptManager.RegisterStartupScript(
                upVoucherPosting,
                upVoucherPosting.GetType(),
                "hideVoucherEntryModal",
                "voucherPostingModalHide();",
                true);
        }

        private bool TryGetCompanyIdSilent(out long companyId)
        {
            return TryGetSessionCompanyIdSilent(out companyId);
        }

        private Currency GetBdtCurrency(long companyId)
        {
            return CurrencyService.GetCurrencies(companyId)
                .FirstOrDefault(c => string.Equals(c.CurrencyCode, "BDT", StringComparison.OrdinalIgnoreCase));
        }

        private void SelectDefaultCurrency()
        {
            if (!TryGetCompanyIdSilent(out var companyId))
            {
                txtExchangeRate.Text = "1";
                return;
            }

            var bdt = GetBdtCurrency(companyId);
            if (bdt == null)
            {
                if (ddlCurrency.Items.Count > 0)
                {
                    ddlCurrency.SelectedIndex = 0;
                    ApplyCurrencyExchangeRate();
                }
                else
                {
                    txtExchangeRate.Text = "1";
                }

                return;
            }

            var value = bdt.CurrencyId.ToString();
            if (ddlCurrency.Items.FindByValue(value) != null)
            {
                ddlCurrency.SelectedValue = value;
            }

            txtExchangeRate.Text = bdt.ExchangeRate.ToString(CultureInfo.InvariantCulture);
        }

        private void ApplyCurrencyExchangeRate()
        {
            if (!long.TryParse(ddlCurrency.SelectedValue, out var currencyId) || currencyId <= 0)
            {
                txtExchangeRate.Text = "1";
                UpdateLineValueFromInputs();
                return;
            }

            try
            {
                var currency = CurrencyService.GetCurrencyById(currencyId);
                txtExchangeRate.Text = currency.ExchangeRate.ToString(CultureInfo.InvariantCulture);
            }
            catch (ArgumentOutOfRangeException)
            {
                txtExchangeRate.Text = "1";
            }

            UpdateLineValueFromInputs();
        }

        private void TrySelectDefaultCostCenter()
        {
            if (ddlCostCenter.Items.Count == 2)
            {
                ddlCostCenter.SelectedIndex = 1;
            }
        }
    }
}