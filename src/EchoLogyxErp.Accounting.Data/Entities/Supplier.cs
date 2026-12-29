using System;

namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class Supplier
    {
        public int SupplierID { get; set; }

        public string SupplierName { get; set; }

        public string ContactPerson { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string Country { get; set; }

        public DateTime CreatedDate { get; set; }
        public long? PayableAccountId { get; set; }

        public bool IsActive { get; set; }
    }
}
