using System;
using System.IO;
using System.Web;
using System.Web.UI;
using EchoLogyxErp.Accounting.Service.Services;
using EchoLogyxErp.Accounting.Shared.Helper.SessionHelper;
using EchoLogyxErp.Accounting.Web.App_Start;
using EchoLogyxErp.Accounting.Web.Reporting;
using Ninject;

namespace EchoLogyxErp.Accounting.Web
{
    public partial class VoucherReportPdf : SecurePage
    {
        private const string ReportFileName = "VoucherReport.rdlc";

        [Inject]
        public IReportService ReportService { get; set; }

        [Inject]
        public IVoucherPostingService VoucherPostingService { get; set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            NinjectWebCommon.Kernel.Inject(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (PortalContext.CurrentUser == null)
            {
                WriteError(401, "Sign in to export reports.");
                return;
            }

            if (!long.TryParse(Request.QueryString["voucherId"], out var voucherId) || voucherId <= 0)
            {
                WriteError(400, "A valid voucher id is required.");
                return;
            }

            var voucher = VoucherPostingService.GetVoucher(voucherId);
            if (voucher == null)
            {
                WriteError(404, "Voucher not found.");
                return;
            }

            var reportPath = Server.MapPath("~/Reports/" + ReportFileName);
            if (!File.Exists(reportPath))
            {
                WriteError(500, "Report template " + ReportFileName + " was not found.");
                return;
            }

            try
            {
                var rows = ReportService.GetVoucherReport(voucher.CompanyId, voucherId);
                if (rows == null || rows.Count == 0)
                {
                    WriteError(404, "No report data for this voucher.");
                    return;
                }

                var pdfBytes = RdlcPdfExporter.RenderVoucherReport(reportPath, rows);
                var safePostNo = string.IsNullOrWhiteSpace(voucher.PostNo)
                    ? voucherId.ToString()
                    : voucher.PostNo.Trim();
                var downloadName = "Voucher_" + safePostNo + ".pdf";

                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "inline; filename=\"" + downloadName + "\"");
                Response.AddHeader("Content-Length", pdfBytes.Length.ToString());
                Response.BinaryWrite(pdfBytes);
                Response.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                WriteError(500, ex.Message);
            }
        }

        private void WriteError(int statusCode, string message)
        {
            Response.Clear();
            Response.StatusCode = statusCode;
            Response.ContentType = "text/plain";
            Response.Write(message ?? "Error");
            Response.End();
        }
    }
}