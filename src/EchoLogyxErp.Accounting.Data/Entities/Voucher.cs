using System;
using System.Collections.Generic;
namespace EchoLogyxErp.Accounting.Data.Entities
{
    public class Voucher
    {
        public long VoucherId { get; set; }

        public long CompanyId { get; set; }

        public long VoucherTypeId { get; set; }

        public long? PaymentModeId { get; set; }

        public string PostNo { get; set; }

        public DateTime PostDate { get; set; }

        public string VoucherNo { get; set; }

        public string Description { get; set; }

        public string ReferenceNo { get; set; }

        public string DinNo { get; set; }

        public string ChequeNo { get; set; }

        public DateTime? ChequeDate { get; set; }

        public string PayType { get; set; }

        public string AccountName { get; set; }

        public string VoucherStatus { get; set; } = "Submitted";

        public long? ApprovedBy { get; set; }

        public DateTime? ApprovedDate { get; set; }

        public string RejectionReason { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public long? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public List<VoucherLine> Lines { get; set; } = new List<VoucherLine>();
    }
}