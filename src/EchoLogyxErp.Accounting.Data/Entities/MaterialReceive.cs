using System;

namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class MaterialReceive
    {
        public long MaterialReceiveId { get; set; }

        public string MRRNo { get; set; }

        public string PoNo { get; set; }

        public long CompanyId { get; set; }

        public int SupplierId { get; set; }

        public string ReceiveNo { get; set; }

        public DateTime ReceiveDate { get; set; }

        public string BillNo { get; set; }

        public DateTime? BillDate { get; set; }

        public long AccountId { get; set; }

        public string Remarks { get; set; }

        public DateTime CreatedDate { get; set; }

        public string SupplierName { get; set; }

        public string AccountCode { get; set; }

        public string AccountName { get; set; }
    }
}