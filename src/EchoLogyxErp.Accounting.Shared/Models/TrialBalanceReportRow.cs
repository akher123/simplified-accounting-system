using System;

namespace EchoLogyxErp.Accounting.Shared.Models
{
    /// <summary>
    /// Row shape for TrialBalanceReport.rdlc (TrialBalanceReportDataSet).
    /// Property names match SQL column aliases for Dapper mapping.
    /// </summary>
    public sealed class TrialBalanceReportRow
    {
        public string AC_CODE { get; set; }

        public string MAIN_CODE { get; set; }

        public string SUB_CODE { get; set; }

        public string SUB_NAME { get; set; }

        public decimal OPENING { get; set; }

        public decimal DR_AMT { get; set; }

        public decimal CR_AMT { get; set; }

        public decimal USER_ID { get; set; }

        public DateTime FROM_DATE { get; set; }

        public DateTime TO_DATE { get; set; }

        public string AC_NAME { get; set; }

        public string MAIN_NAME { get; set; }

        public string COMP_NAME { get; set; }

        public string COMP_ADDRESS { get; set; }

        public string PRNT_NAME { get; set; }

        public string MAP_NAME { get; set; }

        public string MAP_CODE { get; set; }

        public string PARENT_CODE { get; set; }
    }
}