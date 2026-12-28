namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class VoucherType
    {
        public long VoucherTypeId { get; set; }

        public string TypeName { get; set; } = string.Empty;

        public string TypeCode { get; set; } = string.Empty;

        public string Remarks { get; set; }
    }
}
