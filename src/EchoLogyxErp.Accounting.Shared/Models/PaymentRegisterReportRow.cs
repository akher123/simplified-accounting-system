using System;

namespace EchoLogyxErp.Accounting.Shared.Models
{
    /// <summary>
    /// Row shape for accounting.GetPaymentRegisterReport (PaymentRegisterReport.rdlc / PaymentRegisterReportDataSet).
    /// </summary>
    public sealed class PaymentRegisterReportRow
    {
        public long SL_NO { get; set; }

        public DateTime PAYMENT_DATE { get; set; }

        public string VOUCHER_NO { get; set; }

        public string SUPPLIER_CODE { get; set; }

        public string SUPPLIER_NAME { get; set; }

        public string INVOICE_NO { get; set; }

        public string PAYMENT_METHOD { get; set; }

        public string BANK_ACCOUNT { get; set; }

        public string CHEQUE_NO { get; set; }

        public string REFERENCE_NO { get; set; }

        public decimal PAYMENT_AMOUNT { get; set; }

        public string REMARKS { get; set; }

        public string COMP_NAME { get; set; }

        public string COMP_ADDRESS { get; set; }

        public DateTime? FROM_DATE { get; set; }

        public DateTime? TO_DATE { get; set; }

        public string DATE_RANGE_LABEL { get; set; }

        public long USER_ID { get; set; }
    }
}