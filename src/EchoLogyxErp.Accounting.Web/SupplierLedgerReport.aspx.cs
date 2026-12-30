using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;
using EchoLogyxErp.Accounting.Web.App_Start;
using Microsoft.Reporting.WebForms;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class SupplierLedgerReport : SecurePage
    {
        private const string ReportDataSetName = "SupplierLedgerReportDataSet";
        private const long PayableAccountMainId = 16;

        [Inject]
        public IReportService ReportService { get; set; }

        [Inject]
        public IChartOfAccountService ChartOfAccountService { get; set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            NinjectWebCommon.Kernel.Inject(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var user = PortalContext.CurrentUser;
            if (user == null)
            {
                return;
            }

            if (!IsPostBack)
            {
                var today = DateTime.Today;
                txtFromDate.Text = new DateTime(today.Year, today.Month, 1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                txtToDate.Text = today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            if (!IsPostBack && user.CompanyId > 0)
            {
                RegisterAccountScript(user.CompanyId);
            }
        }

        protected void btnViewReport_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            var user = PortalContext.CurrentUser;
            if (user == null || user.CompanyId <= 0)
            {
                ShowMessage("Your session has no company assigned. Contact an administrator.");
                return;
            }

            if (!TryParseDate(txtFromDate.Text, out var fromDate) || !TryParseDate(txtToDate.Text, out var toDate))
            {
                ShowMessage("Enter valid from and to dates.");
                return;
            }

            if (!long.TryParse(hfSupplierAccountId.Value, out var accountId) || accountId <= 0)
            {
                ShowMessage("Select a payable account from the list.");
                return;
            }

            var reportPath = Server.MapPath("~/Reports/SupplierLedgerReport.rdlc");
            if (!File.Exists(reportPath))
            {
                ShowMessage("Report template SupplierLedgerReport.rdlc was not found.");
                return;
            }

            try
            {
                var rows = ReportService.GetSupplierLedgerReport(
                    user.CompanyId,
                    user.UserId,
                    accountId,
                    fromDate,
                    toDate);

                rvSupplierLedger.LocalReport.ReportPath = reportPath;
                rvSupplierLedger.LocalReport.DataSources.Clear();
                rvSupplierLedger.LocalReport.DataSources.Add(new ReportDataSource(ReportDataSetName, rows));
                rvSupplierLedger.LocalReport.Refresh();

                pnlReportPlaceholder.Visible = false;
                pnlReport.Visible = true;
                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
                pnlReport.Visible = false;
                pnlReportPlaceholder.Visible = true;
            }
        }

        protected void valAccount_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (!long.TryParse(hfSupplierAccountId.Value, out var accountId) || accountId <= 0)
            {
                args.IsValid = false;
                return;
            }

            var user = PortalContext.CurrentUser;
            args.IsValid = user != null
                && user.CompanyId > 0
                && ChartOfAccountService.IsAccountUnderMain(user.CompanyId, accountId, PayableAccountMainId);
        }

        private void RegisterAccountScript(long companyId)
        {
            var accounts = ChartOfAccountService
                .GetGlAccountsByAccountMain(companyId, PayableAccountMainId)
                .Select(a => new
                {
                    id = a.AccountId,
                    code = a.AccountCode ?? string.Empty,
                    name = a.AccountName ?? string.Empty,
                    label = UiDisplayText.FormatCodeAndName(a.AccountCode, a.AccountName)
                })
                .ToList();

            var json = new JavaScriptSerializer().Serialize(accounts);
            var script = new StringBuilder();
            script.Append("window.supplierLedgerAccounts=");
            script.Append(json);
            script.Append(";");
            Page.ClientScript.RegisterStartupScript(GetType(), "supplierLedgerAccounts", script.ToString(), true);
        }

        private static bool TryParseDate(string text, out DateTime date)
        {
            return DateTime.TryParseExact(
                text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date);
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.Visible = true;
        }
    }
}