using System;

namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class Company
    {
        public long CompanyId { get; set; }

        public string CompanyCode { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;

        public string Description { get; set; }

        public string Prefix { get; set; }

        public string Address { get; set; }

        public long CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public long UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }

}
