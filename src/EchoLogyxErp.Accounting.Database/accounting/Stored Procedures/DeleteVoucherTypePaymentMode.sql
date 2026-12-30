
CREATE   PROCEDURE accounting.DeleteVoucherTypePaymentMode
    @VoucherTypePaymentModeId BIGINT,
    @Success                  BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @VoucherTypePaymentModeId <= 0
        RETURN;

    DELETE FROM accounting.VoucherTypePaymentMode
    WHERE VoucherTypePaymentModeId = @VoucherTypePaymentModeId;

    SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END