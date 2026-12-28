namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class PaymentMode
    {
        public long PaymentModeId { get; set; }

        public long CompanyId { get; set; }

        public string ModeName { get; set; } = string.Empty;

        public string ModeCode { get; set; } = string.Empty;

        public string ShortName { get; set; }

        public string Remarks { get; set; }
    }
}