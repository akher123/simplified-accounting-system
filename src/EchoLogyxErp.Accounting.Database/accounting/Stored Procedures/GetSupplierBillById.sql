
CREATE   PROCEDURE accounting.GetSupplierBillById
    @SupplierBillId BIGINT,
    @CompanyId      BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sb.SupplierBillId,
        sb.SupplierBillNo,
        sb.CompanyId,
        sb.SupplierId,
        sb.BillDate,
        sb.TotalAmount,
        sb.Status,
        sb.Remarks,
        sb.CreatedBy,
        sb.CreatedDate,
        sb.SubmittedBy,
        sb.SubmittedDate,
        sb.VerifiedBy,
        sb.VerifiedDate,
        sb.RejectionReason,
        sb.VoucherId,
        sb.PostedDate,
        ISNULL(s.SupplierName, N'') AS SupplierName,
        ISNULL(v.PostNo, N'') AS VoucherPostNo,
        ISNULL(v.VoucherNo, N'') AS VoucherNo,
        ISNULL(v.VoucherStatus, N'') AS VoucherStatus
    FROM accounting.SupplierBill sb
    LEFT JOIN accounting.Supplier s ON s.SupplierID = sb.SupplierId
    LEFT JOIN accounting.Voucher v ON v.VoucherId = sb.VoucherId
    WHERE sb.SupplierBillId = @SupplierBillId
      AND sb.CompanyId = @CompanyId;
END