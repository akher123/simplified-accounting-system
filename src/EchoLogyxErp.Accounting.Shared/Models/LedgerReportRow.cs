using System;

namespace EchoLogyxErp.Accounting.Shared.Models
{
    /// <summary>
    /// Row shape for LedgerReport.rdlc (LedgerReportDataSet).
    /// </summary>
    public sealed class LedgerReportRow
    {
        public string POST_ID { get; set; }

        public string VOUCHER_NO { get; set; }

        public DateTime? POST_DATE { get; set; }

        public string DESCRIPTION { get; set; }

        public decimal DR_AMT { get; set; }

        public decimal CR_AMT { get; set; }

        public decimal BALANCE { get; set; }

        public string XSTATUS { get; set; }

        public decimal USER_ID { get; set; }

        public DateTime FROM_DATE { get; set; }

        public DateTime TO_DATE { get; set; }

        public string COMP_NAME { get; set; }

        public string ACCOUNT_NAME { get; set; }

        public string ACCOUNT_CODE { get; set; }

        public string COMP_ADDRESS { get; set; }

        public string VCH_TYPE { get; set; }

        public string SUB_NAME { get; set; }
    }
}