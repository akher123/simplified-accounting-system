using System;

namespace EchoLogyxErp.Accounting.Shared.Models
{
    /// <summary>
    /// Row from accounting.GetApAgingGlMovements (input to open-item FIFO).
    /// </summary>
    public sealed class ApAgingMovementRow
    {
        public string COMP_NAME { get; set; }

        public string COMP_ADDRESS { get; set; }

        public DateTime AS_OF_DATE { get; set; }

        public long USER_ID { get; set; }

        public int SUPPLIER_ID { get; set; }

        public string SUPPLIER_CODE { get; set; }

        public string SUPPLIER_NAME { get; set; }

        public long VOUCHER_LINE_ID { get; set; }

        public DateTime POST_DATE { get; set; }

        public DateTime AGING_DATE { get; set; }

        public decimal DEBIT_AMOUNT { get; set; }

        public decimal CREDIT_AMOUNT { get; set; }
    }
}