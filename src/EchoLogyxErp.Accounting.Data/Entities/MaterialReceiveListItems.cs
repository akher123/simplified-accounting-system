using System;

namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class MaterialReceiveListItem
    {
        public long MaterialReceiveId { get; set; }

        public string MRRNo { get; set; }

        public string PoNo { get; set; }

        public string ReceiveNo { get; set; }

        public DateTime ReceiveDate { get; set; }

        public string SupplierName { get; set; }

        public decimal LineTotal { get; set; }
    }

    public class MaterialReceiveDetailListItem
    {
        public long MaterialReceiveDetailId { get; set; }

        public long MaterialReceiveId { get; set; }

        public int ItemId { get; set; }

        public string ItemCode { get; set; }

        public string ItemName { get; set; }

        public string Uom { get; set; }

        public decimal Quantity { get; set; }

        public decimal Rate { get; set; }

        public decimal Amount { get; set; }
    }

    public class MaterialReceiveTempDetailListItem
    {
        public long MaterialReceiveTempDetailId { get; set; }

        public long CompanyId { get; set; }

        public long UserId { get; set; }

        public int ItemId { get; set; }

        public string ItemCode { get; set; }

        public string ItemName { get; set; }

        public string Uom { get; set; }

        public decimal Quantity { get; set; }

        public decimal Rate { get; set; }

        public decimal Amount { get; set; }
    }

    public class ItemListItem
    {
        public int ItemId { get; set; }

        public string ItemCode { get; set; }

        public string ItemName { get; set; }

        public string Uom { get; set; }
    }

    public class MaterialReceiveTempDetail
    {
        public long MaterialReceiveTempDetailId { get; set; }

        public long CompanyId { get; set; }

        public long UserId { get; set; }

        public int ItemId { get; set; }

        public decimal Quantity { get; set; }

        public decimal Rate { get; set; }
    }

    public sealed class MaterialReceiveSaveResult
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public long SavedMaterialReceiveId { get; set; }
    }

    public sealed class MaterialReceiveDeleteResult
    {
        public bool Success { get; set; }

        public string Message { get; set; }
    }

    public sealed class MaterialReceiveTempSaveResult
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public long NewTempDetailId { get; set; }
    }
}