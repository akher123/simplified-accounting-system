
CREATE   PROCEDURE accounting.DeleteVoucherTempLine
    @VoucherTempLineId BIGINT,
    @CompanyId         BIGINT,
    @UserId            BIGINT,
    @Success           BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    DELETE FROM accounting.VoucherTempLine
    WHERE VoucherTempLineId = @VoucherTempLineId
      AND CompanyId = @CompanyId
      AND UserId = @UserId;

    SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END