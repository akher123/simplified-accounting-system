using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.UI;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;
using EchoLogyxErp.Accounting.Web.App_Start;
using Microsoft.Reporting.WebForms;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class PaymentRegisterReport : SecurePage
    {
        private const string ReportDataSetName = "PaymentRegisterReportDataSet";

        [Inject]
        public IReportService ReportService { get; set; }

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

            var reportPath = Server.MapPath("~/Reports/PaymentRegisterReport.rdlc");
            if (!File.Exists(reportPath))
            {
                ShowMessage("Report template PaymentRegisterReport.rdlc was not found.");
                return;
            }

            try
            {
                var rows = ReportService.GetPaymentRegisterReport(
                    user.CompanyId,
                    user.UserId,
                    fromDate,
                    toDate);

                if (!rows.Any())
                {
                    ShowMessage("No payments found for the selected filters.");
                    pnlReport.Visible = false;
                    pnlReportPlaceholder.Visible = true;
                    return;
                }

                rvPaymentRegister.LocalReport.ReportPath = reportPath;
                rvPaymentRegister.LocalReport.DataSources.Clear();
                rvPaymentRegister.LocalReport.DataSources.Add(new ReportDataSource(ReportDataSetName, rows));
                rvPaymentRegister.LocalReport.Refresh();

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