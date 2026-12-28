using System;
using System.Globalization;
using System.IO;
using System.Web.UI;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;
using EchoLogyxErp.Accounting.Web.App_Start;
using Microsoft.Reporting.WebForms;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class TrialBalanceReport : SecurePage
    {
        private const string ReportDataSetName = "TrialBalanceReportDataSet";

        [Inject]
        public ITrialBalanceReportService TrialBalanceReportService { get; set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            NinjectWebCommon.Kernel.Inject(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            var user = PortalContext.CurrentUser;
            if (user == null)
            {
                return;
            }

            lblCompanyName.Text = string.IsNullOrWhiteSpace(user.CompanyName) ? "(No company)" : user.CompanyName;

            var today = DateTime.Today;
            txtFromDate.Text = new DateTime(today.Year, today.Month, 1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            txtToDate.Text = today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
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

            var reportPath = Server.MapPath("~/Reports/TrialBalanceReport.rdlc");
            if (!File.Exists(reportPath))
            {
                ShowMessage("Report template TrialBalanceReport.rdlc was not found.");
                return;
            }

            try
            {
                var rows = TrialBalanceReportService.GetTrialBalanceReport(
                    user.CompanyId,
                    user.UserId,
                    fromDate,
                    toDate);

                rvTrialBalance.LocalReport.ReportPath = reportPath;
                rvTrialBalance.LocalReport.DataSources.Clear();
                rvTrialBalance.LocalReport.DataSources.Add(new ReportDataSource(ReportDataSetName, rows));
                rvTrialBalance.LocalReport.Refresh();

                pnlReport.Visible = true;
                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
                pnlReport.Visible = false;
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