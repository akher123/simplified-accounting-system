using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Reporting.WebForms;

namespace EchoLogyxErp.Accounting.Web.Reporting
{
    public static class RdlcPdfExporter
    {
        private const string PdfFormat = "PDF";

        public static byte[] RenderVoucherReport(string reportPath, IEnumerable<object> rows)
        {
            var localReport = new LocalReport
            {
                ReportPath = reportPath
            };
            localReport.DataSources.Add(new ReportDataSource("VoucherReportDataSet", rows));

            const double pageWidth = 8.27;
            const double pageHeight = 5.84;
            const double marginTop = 0.2;
            const double marginLeft = 0.4;
            const double marginRight = 0.1;
            const double marginBottom = 1.0;

            var deviceInfo = BuildDeviceInfo(pageWidth, pageHeight, marginTop, marginLeft, marginRight, marginBottom);

            Warning[] warnings;
            string[] streams;
            string mimeType;
            string encoding;
            string fileNameExtension;

            return localReport.Render(
                PdfFormat,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
        }

        private static string BuildDeviceInfo(
            double pageWidth,
            double pageHeight,
            double marginTop,
            double marginLeft,
            double marginRight,
            double marginBottom)
        {
            var sb = new StringBuilder();
            sb.Append("<DeviceInfo>");
            sb.AppendFormat(CultureInfo.InvariantCulture, "<OutputFormat>{0}</OutputFormat>", 2);
            sb.AppendFormat(CultureInfo.InvariantCulture, "<PageWidth>{0}in</PageWidth>", pageWidth);
            sb.AppendFormat(CultureInfo.InvariantCulture, "<PageHeight>{0}in</PageHeight>", pageHeight);
            sb.AppendFormat(CultureInfo.InvariantCulture, "<MarginTop>{0}in</MarginTop>", marginTop);
            sb.AppendFormat(CultureInfo.InvariantCulture, "<MarginLeft>{0}in</MarginLeft>", marginLeft);
            sb.AppendFormat(CultureInfo.InvariantCulture, "<MarginRight>{0}in</MarginRight>", marginRight);
            sb.AppendFormat(CultureInfo.InvariantCulture, "<MarginBottom>{0}in</MarginBottom>", marginBottom);
            sb.Append("</DeviceInfo>");
            return sb.ToString();
        }
    }
}