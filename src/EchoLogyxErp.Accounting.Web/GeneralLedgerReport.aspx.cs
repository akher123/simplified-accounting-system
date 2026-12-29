using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;
using EchoLogyxErp.Accounting.Shared.Models;
using EchoLogyxErp.Accounting.Web.App_Start;
using Microsoft.Reporting.WebForms;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class GeneralLedgerReport : SecurePage
    {
        private const string ReportDataSetName = "LedgerReportDataSet";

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

            if (user.CompanyId > 0)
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

            if (!long.TryParse(hfAccountId.Value, out var accountId) || accountId <= 0)
            {
                ShowMessage("Select an account head from the list.");
                return;
            }

            var reportPath = Server.MapPath("~/Reports/LedgerReport.rdlc");
            if (!File.Exists(reportPath))
            {
                ShowMessage("Report template LedgerReport.rdlc was not found.");
                return;
            }

            try
            {
                var rows = ReportService.GetGeneralLedgerReport(
                    user.CompanyId,
                    user.UserId,
                    accountId,
                    fromDate,
                    toDate);

                rvGeneralLedger.LocalReport.ReportPath = reportPath;
                rvGeneralLedger.LocalReport.DataSources.Clear();
                rvGeneralLedger.LocalReport.DataSources.Add(new ReportDataSource(ReportDataSetName, rows));
                rvGeneralLedger.LocalReport.Refresh();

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
            args.IsValid = long.TryParse(hfAccountId.Value, out var accountId) && accountId > 0;
        }

        private void RegisterAccountScript(long companyId)
        {
            var accounts = FlattenGlAccounts(ChartOfAccountService.GetChartOfAccount(companyId))
                .Select(a => new
                {
                    id = a.RecordId,
                    code = a.Code ?? string.Empty,
                    name = a.Name ?? string.Empty,
                    label = string.Format(CultureInfo.InvariantCulture, "{0} — {1}", a.Code, a.Name)
                })
                .OrderBy(a => a.code)
                .ToList();

            var json = new JavaScriptSerializer().Serialize(accounts);
            var script = new StringBuilder();
            script.Append("window.generalLedgerAccounts=");
            script.Append(json);
            script.Append(";");
            Page.ClientScript.RegisterStartupScript(GetType(), "generalLedgerAccounts", script.ToString(), true);
        }

        private static IEnumerable<ChartOfAccountTreeNode> FlattenGlAccounts(IReadOnlyList<ChartOfAccountTreeNode> roots)
        {
            foreach (var root in roots)
            {
                foreach (var gl in Walk(root))
                {
                    yield return gl;
                }
            }
        }

        private static IEnumerable<ChartOfAccountTreeNode> Walk(ChartOfAccountTreeNode node)
        {
            if (string.Equals(node.ControlCode, "G", StringComparison.OrdinalIgnoreCase))
            {
                yield return node;
            }

            if (node.Items == null)
            {
                yield break;
            }

            foreach (var child in node.Items)
            {
                foreach (var gl in Walk(child))
                {
                    yield return gl;
                }
            }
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