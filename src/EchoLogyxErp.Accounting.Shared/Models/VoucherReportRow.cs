using System;

namespace EchoLogyxErp.Accounting.Shared.Models
{
    /// <summary>
    /// Row shape for VoucherReport.rdlc (VoucherReportDataSet).
    /// Property names match SQL column aliases for Dapper mapping.
    /// </summary>
    public sealed class VoucherReportRow
    {
        public string POST_ID { get; set; }

        public DateTime POST_DATE { get; set; }

        public string COMPANY_NAME { get; set; }

        public string VOUCHER_NO { get; set; }

        public string VOUCHER_TYPE_NAME { get; set; }

        public string DESCRIPTION { get; set; }

        public string EMPLOYEE_NAME { get; set; }

        public string CHQ_NO { get; set; }

        public DateTime? CHQ_DATE { get; set; }

        public string ADDRESS { get; set; }

        public string COST_CENTER_NAME { get; set; }

        public double DR_AMT { get; set; }

        public double CR_AMT { get; set; }

        public string SUB_CLASS_NAME { get; set; }

        public string GL_CODE { get; set; }

        public string REMARKS { get; set; }

        public string AMOUNT_IN_WORD { get; set; }

        public string XSTATUS { get; set; }

        public string PAYMENT_MODE { get; set; }

        public long PAYMENT_MODE_ID { get; set; }

        public string BILL_NO { get; set; }

        public int VOUCHER_TYPE_ID { get; set; }
    }
}