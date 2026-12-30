
CREATE   PROCEDURE accounting.CreatePaymentMode
    @CompanyId      BIGINT,
    @ModeName       NVARCHAR(200),
    @ModeCode       VARCHAR(10),
    @ShortName      NVARCHAR(100) = NULL,
    @Remarks        NVARCHAR(500) = NULL,
    @PaymentModeId  BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @PaymentModeId = 0;

    IF @CompanyId <= 0
       OR LTRIM(RTRIM(ISNULL(@ModeName, N''))) = N''
       OR LTRIM(RTRIM(ISNULL(@ModeCode, N''))) = N''
        RETURN;

    BEGIN TRY
        INSERT INTO accounting.PaymentMode (CompanyId, ModeName, ModeCode, ShortName, Remarks)
        VALUES (@CompanyId, @ModeName, @ModeCode, @ShortName, @Remarks);

        SET @PaymentModeId = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2627, 2601)
            SET @PaymentModeId = 0;
        ELSE
            THROW;
    END CATCH
END