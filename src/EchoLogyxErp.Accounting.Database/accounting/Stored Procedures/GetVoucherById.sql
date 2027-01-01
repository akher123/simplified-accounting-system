
CREATE   PROCEDURE accounting.GetVoucherById
    @VoucherId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        VoucherId, CompanyId, VoucherTypeId, PaymentModeId, PostNo, PostDate,
        VoucherNo, Description, ReferenceNo, DinNo, ChequeNo, ChequeDate,
        PayType, AccountName, VoucherStatus, ApprovedBy, ApprovedDate, RejectionReason,
        CreatedBy, CreatedDate, UpdatedBy, UpdatedDate,
        CAST(CASE WHEN EXISTS (SELECT 1 FROM accounting.SupplierBill sb WHERE sb.VoucherId = v.VoucherId)
                  THEN 1 ELSE 0 END AS BIT) AS IsFromSupplierBill
    FROM accounting.Voucher v
    WHERE v.VoucherId = @VoucherId;
END