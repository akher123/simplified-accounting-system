namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class Account
    {
        public long AccountId { get; set; }

        public long CompanyId { get; set; }

        public long AccountMainId { get; set; }

        public long AccountMapId { get; set; }

        public string AccountCode { get; set; }

        public string AccountName { get; set; }

        public string LegacyCode { get; set; }

        public string SerialNo { get; set; }
    }
}
