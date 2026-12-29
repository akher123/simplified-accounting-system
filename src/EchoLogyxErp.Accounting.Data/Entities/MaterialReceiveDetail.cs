namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class MaterialReceiveDetail
    {
        public long MaterialReceiveDetailId { get; set; }

        public long MaterialReceiveId { get; set; }

        public int ItemId { get; set; }

        public decimal Quantity { get; set; }

        public decimal Rate { get; set; }

        public decimal Amount { get; set; }
    }
}