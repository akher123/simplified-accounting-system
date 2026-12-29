using System;

namespace EchoLogyxErp.Accounting.Shared.Models
{
    /// <summary>
    /// Row shape for ApAgingReport.rdlc (ApAgingReportDataSet).
    /// </summary>
    public sealed class ApAgingReportRow
    {
        public string COMP_NAME { get; set; }

        public string COMP_ADDRESS { get; set; }

        public DateTime AS_OF_DATE { get; set; }

        public string AS_OF_LABEL { get; set; }

        public long USER_ID { get; set; }

        public string SUPPLIER_CODE { get; set; }

        public string SUPPLIER_NAME { get; set; }

        public decimal AMT_0_30 { get; set; }

        public decimal AMT_31_60 { get; set; }

        public decimal AMT_61_90 { get; set; }

        public decimal AMT_OVER_90 { get; set; }

        public decimal TOTAL_PAYABLE { get; set; }
    }
}