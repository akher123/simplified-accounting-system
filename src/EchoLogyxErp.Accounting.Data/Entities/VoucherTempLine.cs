namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class VoucherTempLine
    {
        public long VoucherTempLineId { get; set; }

        public long CompanyId { get; set; }

        public long UserId { get; set; }

        public long VoucherTypeId { get; set; }

        public long AccountId { get; set; }

        public long CostCenterId { get; set; }

        public long? CurrencyId { get; set; }

        public decimal DebitAmount { get; set; }

        public decimal CreditAmount { get; set; }

        public string Description { get; set; }

        public decimal? ExchangeRate { get; set; }

        public string BillNo { get; set; }

        public string BillReferenceNo { get; set; }

        public string BillDetailNo { get; set; }

        public string BillKey { get; set; }
    }
}