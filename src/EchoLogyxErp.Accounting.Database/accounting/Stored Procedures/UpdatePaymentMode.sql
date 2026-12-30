
CREATE   PROCEDURE accounting.UpdatePaymentMode
    @PaymentModeId BIGINT,
    @CompanyId     BIGINT,
    @ModeName      NVARCHAR(200),
    @ModeCode      VARCHAR(10),
    @ShortName     NVARCHAR(100) = NULL,
    @Remarks       NVARCHAR(500) = NULL,
    @Success       BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;

    IF @PaymentModeId <= 0 OR @CompanyId <= 0
       OR LTRIM(RTRIM(ISNULL(@ModeName, N''))) = N''
       OR LTRIM(RTRIM(ISNULL(@ModeCode, N''))) = N''
        RETURN;

    BEGIN TRY
        UPDATE accounting.PaymentMode
        SET
            CompanyId  = @CompanyId,
            ModeName   = @ModeName,
            ModeCode   = @ModeCode,
            ShortName  = @ShortName,
            Remarks    = @Remarks
        WHERE PaymentModeId = @PaymentModeId;

        SET @Success = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2627, 2601)
            SET @Success = 0;
        ELSE
            THROW;
    END CATCH
END