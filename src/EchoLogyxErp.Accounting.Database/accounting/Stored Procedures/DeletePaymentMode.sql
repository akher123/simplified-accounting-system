
CREATE   PROCEDURE accounting.DeletePaymentMode
    @PaymentModeId BIGINT,
    @Success       BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @PaymentModeId <= 0
        RETURN;

    BEGIN TRY
        DELETE FROM accounting.PaymentMode
        WHERE PaymentModeId = @PaymentModeId;

        SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            SET @Success = 0;
        ELSE
            THROW;
    END CATCH
END