using System;

namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class SupplierBill
    {
        public long SupplierBillId { get; set; }

        public string SupplierBillNo { get; set; }

        public long CompanyId { get; set; }

        public int SupplierId { get; set; }

        public DateTime BillDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; }

        public string Remarks { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public long? SubmittedBy { get; set; }

        public DateTime? SubmittedDate { get; set; }

        public long? VerifiedBy { get; set; }

        public DateTime? VerifiedDate { get; set; }

        public string RejectionReason { get; set; }

        public long? VoucherId { get; set; }

        public DateTime? PostedDate { get; set; }

        public string SupplierName { get; set; }

        public string VoucherPostNo { get; set; }

        public string VoucherNo { get; set; }

        public string VoucherStatus { get; set; }
    }

    public class SupplierBillListItem
    {
        public long SupplierBillId { get; set; }

        public string SupplierBillNo { get; set; }

        public DateTime BillDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; }

        public string SupplierName { get; set; }

        public string Remarks { get; set; }

        public long? VoucherId { get; set; }

        public DateTime? PostedDate { get; set; }

        public string VoucherPostNo { get; set; }

        public string VoucherStatus { get; set; }
    }

    public class SupplierBillJournalPreviewLine
    {
        public string LineType { get; set; }

        public long? SupplierBillDetailId { get; set; }

        public long AccountId { get; set; }

        public string AccountCode { get; set; }

        public string AccountName { get; set; }

        public decimal DebitAmount { get; set; }

        public decimal CreditAmount { get; set; }

        public string BillNo { get; set; }

        public DateTime? BillDate { get; set; }

        public string LineDescription { get; set; }
    }

    public class SupplierBillDetailListItem
    {
        public long SupplierBillDetailId { get; set; }

        public long SupplierBillId { get; set; }

        public long MaterialReceiveId { get; set; }

        public decimal Amount { get; set; }

        public string MRRNo { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime? InvoiceDate { get; set; }

        public string PoNo { get; set; }

        public string ReceiveNo { get; set; }

        public DateTime ReceiveDate { get; set; }

        public long AccountId { get; set; }

        public string AccountCode { get; set; }

        public string AccountName { get; set; }
    }

    public class BillableMaterialReceiveListItem
    {
        public long MaterialReceiveId { get; set; }

        public string MRRNo { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime? InvoiceDate { get; set; }

        public string PoNo { get; set; }

        public string ReceiveNo { get; set; }

        public DateTime ReceiveDate { get; set; }

        public decimal LineTotal { get; set; }

        public bool IsSelected { get; set; }
    }

    public sealed class SupplierBillSaveResult
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public long SavedSupplierBillId { get; set; }
    }

    public sealed class SupplierBillActionResult
    {
        public bool Success { get; set; }

        public string Message { get; set; }
    }
}