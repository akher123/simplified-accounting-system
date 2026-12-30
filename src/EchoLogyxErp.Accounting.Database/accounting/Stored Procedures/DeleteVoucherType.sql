
CREATE   PROCEDURE accounting.DeleteVoucherType
    @VoucherTypeId BIGINT,
    @Success       BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @VoucherTypeId <= 0
        RETURN;

    BEGIN TRY
        DELETE FROM accounting.VoucherType
        WHERE VoucherTypeId = @VoucherTypeId;

        SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            SET @Success = 0;
        ELSE
            THROW;
    END CATCH
END