using System;

namespace EchoLogyxErp.Accounting.Shared.Models
{
    [Serializable]
    public class VoucherListItem
    {
        public long VoucherId { get; set; }

        public long CompanyId { get; set; }

        public string PostNo { get; set; }

        public string VoucherNo { get; set; }

        public string TypeCode { get; set; }

        public string TypeName { get; set; }

        public DateTime PostDate { get; set; }

        public long VoucherTypeId { get; set; }

        public string Description { get; set; }

        public string ChequeNo { get; set; }

        public DateTime? ChequeDate { get; set; }

        public string AccountName { get; set; }

        public decimal TotalAmount { get; set; }

        public string VoucherStatus { get; set; }

        public string RejectionReason { get; set; }

        public string ApprovedByDisplayName { get; set; }

        public int TotalRecords { get; set; }
    }

    public class VoucherLineListItem
    {
        public long VoucherLineId { get; set; }

        public long VoucherId { get; set; }

        public long AccountId { get; set; }

        public string AccountCode { get; set; }

        public string AccountName { get; set; }

        public long CostCenterId { get; set; }

        public string CostCenterName { get; set; }

        public long? CurrencyId { get; set; }

        public decimal DebitAmount { get; set; }

        public decimal CreditAmount { get; set; }

        public string Description { get; set; }

        public decimal? ExchangeRate { get; set; }

        public string BillNo { get; set; }

        public string BillReferenceNo { get; set; }

        public string BillDetailNo { get; set; }

        public string BillKey { get; set; }
    }

    public class VoucherTempLineListItem : VoucherLineListItem
    {
        public long VoucherTempLineId { get; set; }

        public long CompanyId { get; set; }

        public long UserId { get; set; }

        public long VoucherTypeId { get; set; }
    }

    [Serializable]
    public class PendingBillListItem
    {
        public string BillReferenceNo { get; set; }

        public string VoucherNo { get; set; }

        public string BillNo { get; set; }

        public DateTime PostDate { get; set; }

        public string Description { get; set; }

        public decimal BillAmount { get; set; }

        public decimal PayAmount { get; set; }

        public decimal FinalAmount { get; set; }

        public long SourceVoucherLineId { get; set; }

        public string BillDetailNo { get; set; }

        public string BillKey { get; set; }

        public string AccountCode { get; set; }

        public string AccountName { get; set; }
    }

    public class VoucherTempBalance
    {
        public bool IsBalanced { get; set; }

        public decimal DebitTotal { get; set; }

        public decimal CreditTotal { get; set; }

        public decimal SuggestedDebit { get; set; }

        public decimal SuggestedCredit { get; set; }
    }
}