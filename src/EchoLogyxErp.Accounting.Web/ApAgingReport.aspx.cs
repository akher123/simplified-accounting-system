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
    public partial class ApAgingReport : SecurePage
    {
        private const string ReportDataSetName = "ApAgingReportDataSet";

        [Inject]
        public IReportService ReportService { get; set; }

        [Inject]
        public ISupplierService SupplierService { get; set; }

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

            txtAsOfDate.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            BindSuppliers();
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

            if (!TryParseDate(txtAsOfDate.Text, out var asOfDate))
            {
                ShowMessage("Enter a valid as-of date.");
                return;
            }

            int? supplierId = null;
            if (int.TryParse(ddlSupplier.SelectedValue, out var parsedId) && parsedId > 0)
            {
                supplierId = parsedId;
            }

            var reportPath = Server.MapPath("~/Reports/ApAgingReport.rdlc");
            if (!File.Exists(reportPath))
            {
                ShowMessage("Report template ApAgingReport.rdlc was not found.");
                return;
            }

            try
            {
                var rows = ReportService.GetApAgingReport(
                    user.CompanyId,
                    user.UserId,
                    asOfDate,
                    supplierId);

                if (!rows.Any())
                {
                    ShowMessage("No payable aging data for the selected filters.");
                    pnlReport.Visible = false;
                    pnlReportPlaceholder.Visible = true;
                    return;
                }

                rvApAging.LocalReport.ReportPath = reportPath;
                rvApAging.LocalReport.DataSources.Clear();
                rvApAging.LocalReport.DataSources.Add(new ReportDataSource(ReportDataSetName, rows));
                rvApAging.LocalReport.Refresh();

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

        private void BindSuppliers()
        {
            ddlSupplier.Items.Clear();
            ddlSupplier.Items.Add(new System.Web.UI.WebControls.ListItem("All suppliers", string.Empty));

            var user = PortalContext.CurrentUser;
            if (user == null || user.CompanyId <= 0)
            {
                return;
            }

            foreach (var supplier in SupplierService.GetSuppliersForCompany(user.CompanyId))
            {
                ddlSupplier.Items.Add(new System.Web.UI.WebControls.ListItem(
                    supplier.SupplierName ?? string.Empty,
                    supplier.SupplierID.ToString(CultureInfo.InvariantCulture)));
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