using System;

namespace EchoLogyxErp.Accounting.Shared.Models
{
    /// <summary>
    /// Row shape for PaymentRegisterReport.rdlc (PaymentRegisterReportDataSet).
    /// </summary>
    public sealed class PaymentRegisterReportRow
    {
        public string COMP_NAME { get; set; }

        public string COMP_ADDRESS { get; set; }

        public DateTime? FROM_DATE { get; set; }

        public DateTime? TO_DATE { get; set; }

        public string DATE_RANGE_LABEL { get; set; }

        public string POST_ID { get; set; }

        public DateTime POST_DATE { get; set; }

        public string VOUCHER_NO { get; set; }

        public string VCH_TYPE { get; set; }

        public string VOUCHER_TYPE_NAME { get; set; }

        public string PAYMENT_MODE { get; set; }

        public string PAYEE_NAME { get; set; }

        public string DESCRIPTION { get; set; }

        public string CHQ_NO { get; set; }

        public DateTime? CHQ_DATE { get; set; }

        public string PAID_FROM_CODE { get; set; }

        public string PAID_FROM_NAME { get; set; }

        public decimal PAYMENT_AMOUNT { get; set; }

        public string VOUCHER_STATUS { get; set; }

        public string PREPARED_BY { get; set; }

        public string APPROVED_BY { get; set; }

        public DateTime? APPROVED_DATE { get; set; }

        public string BILL_REFERENCES { get; set; }

        public string REFERENCE_NO { get; set; }

        public long USER_ID { get; set; }
    }
}