namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class VoucherTypePaymentModeListItem
    {
        public long VoucherTypePaymentModeId { get; set; }

        public long CompanyId { get; set; }

        public long VoucherTypeId { get; set; }

        public string TypeCode { get; set; } = string.Empty;

        public string TypeName { get; set; } = string.Empty;

        public long PaymentModeId { get; set; }

        public string ModeCode { get; set; } = string.Empty;

        public string ModeName { get; set; } = string.Empty;
    }
}