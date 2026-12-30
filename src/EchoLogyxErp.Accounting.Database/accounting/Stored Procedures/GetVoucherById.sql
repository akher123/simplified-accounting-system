
CREATE   PROCEDURE accounting.GetVoucherById
    @VoucherId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        VoucherId, CompanyId, VoucherTypeId, PaymentModeId, PostNo, PostDate,
        VoucherNo, Description, ReferenceNo, DinNo, ChequeNo, ChequeDate,
        PayType, AccountName, VoucherStatus, ApprovedBy, ApprovedDate, RejectionReason,
        CreatedBy, CreatedDate, UpdatedBy, UpdatedDate
    FROM accounting.Voucher
    WHERE VoucherId = @VoucherId;
END