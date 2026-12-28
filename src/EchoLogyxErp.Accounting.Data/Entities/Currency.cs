namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class Currency
    {
        public long CurrencyId { get; set; }

        public long CompanyId { get; set; }

        public string CurrencyCode { get; set; } = string.Empty;

        public string CurrencyName { get; set; } = string.Empty;

        public decimal ExchangeRate { get; set; } = 1m;

        public string Remarks { get; set; }
    }
}