using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper;
using EchoLogyxErp.Accounting.Web.App_Start;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class VoucherPaymentModes : SecurePage
    {
        [Inject]
        public IVoucherTypePaymentModeService VoucherTypePaymentModeService { get; set; }

        [Inject]
        public IPaymentModeService PaymentModeService { get; set; }

        [Inject]
        public IVoucherTypeService VoucherTypeService { get; set; }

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
                BindVoucherTypes();
                RefreshMappingUi();
                BindSummaryGrid();
            }
        }

        protected void ddlFilterCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshMappingUi();
            BindSummaryGrid();
        }

        protected void ddlVoucherType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshMappingUi();
        }

        protected void btnSaveMappings_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(ddlFilterCompany.SelectedValue, out var companyId) || companyId <= 0)
            {
                ShowMessage("Please select a company.", isError: true);
                return;
            }

            if (!long.TryParse(ddlVoucherType.SelectedValue, out var voucherTypeId) || voucherTypeId <= 0)
            {
                ShowMessage("Please select a voucher type.", isError: true);
                return;
            }

            try
            {
                var selectedIds = new List<long>();
                foreach (ListItem item in chkPaymentModes.Items)
                {
                    if (item.Selected && long.TryParse(item.Value, out var modeId))
                    {
                        selectedIds.Add(modeId);
                    }
                }

                if (!VoucherTypePaymentModeService.SetMappedPaymentModes(companyId, voucherTypeId, selectedIds))
                {
                    ShowMessage("Mappings could not be saved.", isError: true);
                    return;
                }

                ShowMessage("Payment mode mappings saved.", isError: false);
                BindPaymentModeCheckboxes();
                BindSummaryGrid();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, isError: true);
            }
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

        private void BindVoucherTypes()
        {
            ddlVoucherType.Items.Clear();
            ddlVoucherType.Items.Add(new ListItem("-- Select voucher type --", string.Empty));
            foreach (var voucherType in VoucherTypeService.GetVoucherTypes())
            {
                ddlVoucherType.Items.Add(new ListItem(
                    UiDisplayText.FormatCodeAndName(voucherType.TypeCode, voucherType.TypeName),
                    voucherType.VoucherTypeId.ToString()));
            }
        }

        private void RefreshMappingUi()
        {
            pnlSelectVoucher.Visible = false;
            pnlNoModes.Visible = false;
            pnlMapping.Visible = false;
            btnSaveMappings.Enabled = true;

            if (!long.TryParse(ddlFilterCompany.SelectedValue, out var companyId) || companyId <= 0)
            {
                pnlSelectVoucher.Visible = true;
                chkPaymentModes.Items.Clear();
                return;
            }

            if (!long.TryParse(ddlVoucherType.SelectedValue, out var voucherTypeId) || voucherTypeId <= 0)
            {
                pnlSelectVoucher.Visible = true;
                chkPaymentModes.Items.Clear();
                return;
            }

            var modes = PaymentModeService.GetPaymentModes(companyId).ToList();
            if (modes.Count == 0)
            {
                pnlNoModes.Visible = true;
                chkPaymentModes.Items.Clear();
                btnSaveMappings.Enabled = false;
                return;
            }

            pnlMapping.Visible = true;
            BindPaymentModeCheckboxes();
        }

        private void BindPaymentModeCheckboxes()
        {
            chkPaymentModes.Items.Clear();

            if (!long.TryParse(ddlFilterCompany.SelectedValue, out var companyId) || companyId <= 0)
            {
                return;
            }

            if (!long.TryParse(ddlVoucherType.SelectedValue, out var voucherTypeId) || voucherTypeId <= 0)
            {
                return;
            }

            var mapped = new HashSet<long>(VoucherTypePaymentModeService.GetMappedPaymentModeIds(companyId, voucherTypeId));

            foreach (var mode in PaymentModeService.GetPaymentModes(companyId))
            {
                var item = new ListItem(
                    UiDisplayText.FormatCodeAndName(mode.ModeCode, mode.ModeName),
                    mode.PaymentModeId.ToString());
                item.Selected = mapped.Contains(mode.PaymentModeId);
                chkPaymentModes.Items.Add(item);
            }
        }

        private void BindSummaryGrid()
        {
            if (!long.TryParse(ddlFilterCompany.SelectedValue, out var companyId) || companyId <= 0)
            {
                gvMappings.DataSource = null;
                gvMappings.DataBind();
                return;
            }

            gvMappings.DataSource = VoucherTypePaymentModeService.GetVoucherTypePaymentModes(companyId, null);
            gvMappings.DataBind();
        }

        private void ShowMessage(string text, bool isError)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = isError ? "alert alert-danger d-block" : "alert alert-success d-block";
            lblMessage.Visible = true;
        }
    }
}