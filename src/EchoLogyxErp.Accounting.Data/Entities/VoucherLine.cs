using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class VoucherLine
    {
        public long VoucherLineId { get; set; }

        public long VoucherId { get; set; }

        public long AccountId { get; set; }

        public long CostCenterId { get; set; }

        public long? CurrencyId { get; set; }

        public decimal DebitAmount { get; set; }

        public decimal CreditAmount { get; set; }

        public string Description { get; set; }

        public decimal ExchangeRate { get; set; }

        public string BillNo { get; set; }

        public string BillReferenceNo { get; set; }

        public string BillDetailNo { get; set; }

        public string BillKey { get; set; }
    }
}
