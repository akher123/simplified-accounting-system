
CREATE   PROCEDURE accounting.DeleteVoucher
    @VoucherId BIGINT,
    @CompanyId BIGINT,
    @Success   BIT OUTPUT,
    @Message   NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;
    SET @Message = NULL;

    IF EXISTS (
        SELECT 1
        FROM accounting.Voucher
        WHERE VoucherId = @VoucherId
          AND CompanyId = @CompanyId
          AND VoucherStatus = N'Approved'
    )
    BEGIN
        SET @Message = N'Approved vouchers cannot be deleted';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM accounting.SupplierBill WHERE VoucherId = @VoucherId AND CompanyId = @CompanyId)
    BEGIN
        SET @Message = N'This voucher comes from a supplier bill and cannot be deleted';
        RETURN;
    END

    DELETE FROM accounting.Voucher
    WHERE VoucherId = @VoucherId AND CompanyId = @CompanyId;

    IF @@ROWCOUNT > 0
    BEGIN
        SET @Success = 1;
        SET @Message = N'Voucher deleted successfully';
    END
    ELSE
        SET @Message = N'Voucher not found';
END